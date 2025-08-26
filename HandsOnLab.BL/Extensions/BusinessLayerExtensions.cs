using HandsOnLab.BL.Profiles;      // DealershipProfile, TemporalTypesProfile
using HandsOnLab.DAL.Extensions;   // AddDataAccessLayerServices(...)
using Microsoft.Extensions.DependencyInjection;

namespace HandsOnLab.BL.Extensions
{
    public static class BusinessLayerServiceExtensions
    {
        public static IServiceCollection AddBusinessLayerServices(this IServiceCollection services)
        {
            // DAL
            services.AddDataAccessLayerServices();

            // AutoMapper — overload lama: (configAction, assemblies)
            services.AddAutoMapper(cfg => { }, typeof(DealershipProfile).Assembly);

            // BL
            services.AddScoped<ICarBL, CarBL>();
            services.AddScoped<IDealerBL, DealerBL>();
            services.AddScoped<IDealerCarBL, DealerCarBL>();
            services.AddScoped<ITestDriveBL, TestDriveBL>();
            services.AddScoped<IGuestBL, GuestBL>();

            return services;
        }

        public static IServiceCollection AddBusinessLayerServices(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccessLayerServices(connectionString);

            services.AddAutoMapper(cfg => { }, typeof(DealershipProfile).Assembly);

            services.AddScoped<ICarBL, CarBL>();
            services.AddScoped<IDealerBL, DealerBL>();
            services.AddScoped<IDealerCarBL, DealerCarBL>();
            services.AddScoped<ITestDriveBL, TestDriveBL>();
            services.AddScoped<IGuestBL, GuestBL>();

            return services;
        }
    }
}
