using LibraryManagement.Domain.Interfaces.Repositories;
using LibraryManagement.Infrasctructure.Context;
using LibraryManagement.Infrasctructure.Messaging;
using LibraryManagement.Infrasctructure.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace LibraryManagement.Infrasctructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseMySql(
                    connectionString,
                    Microsoft.EntityFrameworkCore.ServerVersion.AutoDetect(connectionString),
                    b => b.MigrationsAssembly("LibraryManagement.Infrasctructure")
            ));

            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<IBookLoanRepository, BookLoanRepository>();


            services.AddSingleton<IMongoClient>(sp =>
            {
                var mongoUri = configuration.GetConnectionString("MongoConnection");
                return new MongoClient(mongoUri);
            });

            services.AddMassTransit(x =>
            {
                x.AddConsumer<BookCreatedConsumer>();
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host("rabbitmq", "/", h =>
                    {
                        h.Username("guest");
                        h.Password("guest");
                    });

                    cfg.ConfigureEndpoints(context);
                });
            });

            services.AddScoped<IBookReadRepository, BookReadRepository>();

            return services;
        }
    }
}
