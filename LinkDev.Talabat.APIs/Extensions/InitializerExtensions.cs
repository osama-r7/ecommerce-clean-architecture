using LinkDev.Talabat.Domain.Contracts;

namespace LinkDev.Talabat.APIs.Extensions;

public static class InitializerExtensions
{
    public static async Task<WebApplication> InitializeStoreContextAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var storeContextInitializer = scope.ServiceProvider
            .GetService<IStoreContextInitializer>();
        
        try
        {
            if (storeContextInitializer is null)
                throw new Exception("Store context initializer is null");

            await storeContextInitializer.InitializeAsync();
            await storeContextInitializer.SeedAsync();
        }
        catch (Exception e)
        {
            app.Logger.LogError(e, "An error occured during applying migrations or seeding the database.");
        }


        return app;
    }
}