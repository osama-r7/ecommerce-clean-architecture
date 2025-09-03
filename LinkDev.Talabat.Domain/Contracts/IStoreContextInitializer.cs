namespace LinkDev.Talabat.Domain.Contracts;

public interface IStoreContextInitializer
{
    Task InitializeAsync();
    Task SeedAsync();
}