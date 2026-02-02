
using LibraryManagement.Application;
using LibraryManagement.Infrasctructure;
using Scalar.AspNetCore;

namespace LibraryManagement.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine($"DEBUG: MT_LICENSE is = {Environment.GetEnvironmentVariable("MT_LICENSE")}");
            Environment.SetEnvironmentVariable("MT_UNIT_TEST", "true");

            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddApplication();

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference("docs", options =>
                {
                    options.Title = "Opea - Library docs";
                    options.Layout = ScalarLayout.Classic;
                    options.Theme = ScalarTheme.Kepler;
                    options.Metadata = new Dictionary<string, string>()
                    {
                        { "version", "1.0" },
                        { "description", "Library API documentation" }
                    };
                    options.EnabledClients = new ScalarClient[]
                    {
                        ScalarClient.Libcurl,
                        ScalarClient.RestSharp,
                    };
                    options.DarkMode = true;
                    options.CustomCss = ".scalar-api-reference .scalar-api-reference-header { background-color: #333; }";
                    options.EnabledTargets = new ScalarTarget[]
                    {
                        ScalarTarget.Http,
                        ScalarTarget.CSharp
                    };
                    options.HeaderContent = "<h1>Opea Library Documentation</h1>";
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
