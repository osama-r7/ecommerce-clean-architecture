using LinkDev.Talabat.APIs.Extensions;
using LinkDev.Talabat.Infrastructure.Persistence;
using Scalar.AspNetCore;

namespace LinkDev.Talabat.APIs;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        #region Configure Services

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        builder.Services.AddPersistenceServices(builder.Configuration);

        #endregion

        var app = builder.Build();

        #region Databases Initialization

        await app.InitializeStoreContextAsync();

        #endregion

        #region Configure Middlewares

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();

            app.MapScalarApiReference(options =>
            {
                options.HideClientButton = true;
                options.Theme = ScalarTheme.Mars;
            });
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        #endregion

        await app.RunAsync();
    }
}