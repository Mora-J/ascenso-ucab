namespace Ascenso.Infrastructure.Adapters.Storage;

public sealed class FirebaseStorageOptions
{
    public const string SectionName = "Firebase";

    public string EmulatorHost { get; set; } = "localhost:9199";
    public string Bucket { get; set; } = "ascenso-demo.appspot.com";
}
