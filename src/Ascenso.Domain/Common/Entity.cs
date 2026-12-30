namespace Ascenso.Domain.Common;

public abstract class Entity
{
    public Guid Id { get; protected set; }

    protected Entity()
    {
    }

    protected Entity(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("El identificador de la entidad no puede estar vacío.", nameof(id));
        }

        Id = id;
    }
}
