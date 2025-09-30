
using Electronic.BLL.Services.Abstract;
using Electronic.BLL.Services.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace Electronic.BLL.Extensions
{
    public static class ServicesCollectorExtensions
    {
        public static IServiceCollection AddBLLConfiguration(this IServiceCollection services)
        {
            
            services.AddScoped<IDeviceService, DeviceService>();
            services.AddScoped<IDeviceCategoryService, DeviceCategoryService>();
            services.AddScoped<IPropertyItemService, PropertyItemService>();
            services.AddScoped<IDevicePropertyValueService, DevicePropertyValueService>();
            return services;
        }
    }
}
