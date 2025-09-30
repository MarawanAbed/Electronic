

using Electronic.DAL.Context;
using Electronic.DAL.Repository.Abstraction;
using Electronic.DAL.Repository.Implementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Electronic.DAL.Extensions
{
    public static class ServicesCollectorExtensions
    {
        public static IServiceCollection AddDALConfiguration(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IDeviceCategoryRepository, DeviceCategoryRepository>();
            services.AddScoped<IDeviceRepository, DeviceRepository>();
            services.AddScoped<IPropertyItemRepository, PropertyItemRepository>();
            services.AddScoped<IDevicePropertyValueRepository, DevicePropertyValueRepository>();




            return services;
        }
    }
}
