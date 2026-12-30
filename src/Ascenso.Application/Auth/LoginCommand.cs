using Ascenso.Application.Abstractions;
using Ascenso.Application.Exceptions;
using Ascenso.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace Ascenso.Application.Auth;

public sealed record AuthUserDto(Guid Id, string FullName, string Email, string Role);

public sealed record LoginResponseDto(
    string AccessToken,
    DateTimeOffset ExpiresAtUtc,
    AuthUserDto User);

public sealed record LoginCommand(string Email, string Password) : IRequest<LoginResponseDto>;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
            .EmailAddress().WithMessage("El formato del correo electrónico no es válido.")
            .MaximumLength(200).WithMessage("El correo electrónico excede la longitud máxima permitida.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.")
            .MaximumLength(128).WithMessage("La contraseña excede la longitud máxima permitida.");
    }
}

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponseDto>
{
    private readonly ISeedCatalogRepository _seedCatalogRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(
        ISeedCatalogRepository seedCatalogRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _seedCatalogRepository = seedCatalogRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<LoginResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _seedCatalogRepository.ObtenerUsuarioPorCorreoAsync(
            request.Email.Trim().ToLowerInvariant(),
            cancellationToken);

        if (usuario is null || !_passwordHasher.Verify(request.Password, usuario.PasswordHash))
        {
            throw new InvalidCredentialsException();
        }

        var token = _tokenService.GenerateToken(usuario);
        var userDto = new AuthUserDto(
            usuario.Id,
            usuario.NombreCompleto,
            usuario.Correo,
            usuario.Rol.ToString());

        return new LoginResponseDto(token.AccessToken, token.ExpiresAtUtc, userDto);
    }
}
