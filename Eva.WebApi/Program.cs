
using Asp.Versioning;
using Eva.Domain;
using Eva.Domain.DbContexts;
using Eva.Services;

namespace Eva.WebApi
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers().
                AddNewtonsoftJson();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddServicesLayerDependencies();
            builder.Services.AddDomainLayerDependencies(builder.Configuration);
            builder.Services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = ApiVersionReader.Combine(
                    new QueryStringApiVersionReader("v"),
                    new HeaderApiVersionReader("X-API-Version")
                );
            }).AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });
            builder.Services.AddResponseCaching();


            var app = builder.Build();
            #region Intialize database
            var scope = app.Services.CreateScope();
            var service = scope.ServiceProvider;
            var applicationDbContext = service.GetRequiredService<ApplicationDbContext>();
            await app.ApplyPendingMigraiton(applicationDbContext);
            await app.SeedDate(applicationDbContext);
            app.UseResponseCaching();

            #endregion
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
