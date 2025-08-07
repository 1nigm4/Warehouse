namespace Warehouse.Infrastructure.Adapters.Postgres.Extension
{
    using Domain;
    using Domain.Repositories;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Repositories;

    public static class ServiceCollectionExtension
    {
        /// <summary>
        ///     Добавить интеграцию с Postgres
        /// </summary>
        /// <param name="services">Сервисы</param>
        /// <param name="connectionString">Строка подключения</param>
        /// <exception cref="ArgumentNullException">Не передана строка подключения</exception>
        public static IServiceCollection AddPostgresAdapter(this IServiceCollection services, string? connectionString)
        {
            ArgumentNullException.ThrowIfNull(connectionString);
            services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IBalanceRepository, BalanceRepository>();
            services.AddScoped<IClientRepository, ClientRepository>();
            services.AddScoped<IReceiptDocumentRepository, ReceiptDocumentRepository>();
            services.AddScoped<IReceiptResourceRepository, ReceiptResourceRepository>();
            services.AddScoped<IShipmentDocumentRepository, ShipmentDocumentRepository>();
            services.AddScoped<IShipmentResourceRepository, ShipmentResourceRepository>();
            return services;
        }
    }
}