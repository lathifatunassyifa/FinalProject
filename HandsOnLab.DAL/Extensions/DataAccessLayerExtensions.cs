using HandsOnLab.DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HandsOnLab.DAL.Extensions
{
    public static class DataAccessLayerServiceExtensions
    {
        // Ambil connection string dari IConfiguration (appsettings.json milik API)
        public static IServiceCollection AddDataAccessLayerServices(this IServiceCollection services)
        {
            services.AddDbContext<DealershipProjectContext>((sp, opt) =>
            {
                var cfg = sp.GetRequiredService<IConfiguration>();
                var cs = cfg.GetConnectionString("DealershipProject");
                opt.UseSqlServer(cs);
            });

            // >>> REGISTER REPOSITORY DAL <<<
            services.AddScoped<ICar, CarDAL>();
            services.AddScoped<IDealer, DealerDAL>();
            services.AddScoped<IDealerCar, DealerCarDAL>();
            services.AddScoped<ITestDrive, TestDriveDAL>();
            services.AddScoped<IGuest, GuestDAL>();

            return services;
        }

        // Overload jika ingin menyuplai connection string eksplisit
        public static IServiceCollection AddDataAccessLayerServices(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<DealershipProjectContext>(opt => opt.UseSqlServer(connectionString));

            services.AddScoped<ICar, CarDAL>();
            services.AddScoped<IDealer, DealerDAL>();
            services.AddScoped<IDealerCar, DealerCarDAL>();
            services.AddScoped<ITestDrive, TestDriveDAL>();
            services.AddScoped<IGuest, GuestDAL>();

            return services;
        }
    }
}
