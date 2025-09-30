using Electronic.DAL.Context;
using Electronic.DAL.Entities;
using Electronic.DAL.Repository.Abstraction;
using Microsoft.EntityFrameworkCore;
    
namespace Electronic.DAL.Repository.Implementation
{
    public class DevicePropertyValueRepository(ApplicationDbContext context) : IDevicePropertyValueRepository
    {
        public async Task<List<DevicePropertyValue>> GetAllAsync()
        {
            return await context.DevicePropertyValues
                .Include(v => v.Device)
                .Include(v => v.PropertyItem)
                .ToListAsync();
        }

        public async Task<DevicePropertyValue?> GetByIdAsync(int id)
        {
            return await context.DevicePropertyValues
                .Include(v => v.Device)
                .Include(v => v.PropertyItem)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task AddAsync(DevicePropertyValue value)
        {
            context.DevicePropertyValues.Add(value);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DevicePropertyValue value)
        {
            context.DevicePropertyValues.Update(value);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var value = await context.DevicePropertyValues.FindAsync(id);
            if (value != null)
            {
                context.DevicePropertyValues.Remove(value);
                await context.SaveChangesAsync();
            }
        }

        public async Task<List<DevicePropertyValue>> GetByDeviceIdAsync(int deviceId)
        {
            return await context.DevicePropertyValues
                .Where(v => v.DeviceId == deviceId)
                .Include(v => v.PropertyItem)
                .ToListAsync();
        }

        public async Task<List<DevicePropertyValue>> GetByPropertyItemIdAsync(int propertyItemId)
        {
            return await context.DevicePropertyValues
                .Where(v => v.PropertyItemId == propertyItemId)
                .Include(v => v.Device)
                .ToListAsync();
        }
    }
}
