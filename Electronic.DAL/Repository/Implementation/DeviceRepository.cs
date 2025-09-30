using Electronic.DAL.Context;
using Electronic.DAL.Entities;
using Electronic.DAL.Repository.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace Electronic.DAL.Repository.Implementation
{
    public class DeviceRepository(ApplicationDbContext context) : IDeviceRepository
    {
        public async Task<List<Devices>> GetAllAsync()
        {
            return await context.Devices
                .Include(d => d.DeviceCategory)
                .Include(d => d.DevicePropertyValues)
                .ThenInclude(v => v.PropertyItem)
                .ToListAsync();
        }

        public async Task<Devices?> GetByIdAsync(int id)
        {
            return await context.Devices
                .Include(d => d.DeviceCategory)
                .Include(d => d.DevicePropertyValues)
                .ThenInclude(v => v.PropertyItem)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task AddAsync(Devices device)
        {
            context.Devices.Add(device);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Devices device)
        {
            context.Devices.Update(device);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var device = await context.Devices.FindAsync(id);
            if (device != null)
            {
                context.Devices.Remove(device);
                await context.SaveChangesAsync();
            }
        }

        public async Task<List<DevicePropertyValue>> GetPropertyValuesAsync(int deviceId)
        {
            return await context.DevicePropertyValues
                .Where(v => v.DeviceId == deviceId)
                .Include(v => v.PropertyItem)
                .ToListAsync();
        }
    }
}
