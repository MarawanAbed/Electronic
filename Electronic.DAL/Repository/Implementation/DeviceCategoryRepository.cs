using Electronic.DAL.Context;
using Electronic.DAL.Entities;
using Electronic.DAL.Repository.Abstraction;
using Microsoft.EntityFrameworkCore;
using System;

namespace Electronic.DAL.Repository.Implementation
{
    public class DeviceCategoryRepository(ApplicationDbContext context) : IDeviceCategoryRepository
    {
        public async Task<List<DeviceCategories>> GetAllAsync()
        {
            return await context.DeviceCategories
                .Include(dc => dc.PropertyItems)
                .ToListAsync();
        }

        public async Task<DeviceCategories?> GetByIdAsync(int id)
        {
            return await context.DeviceCategories
                .Include(dc => dc.PropertyItems)
                .FirstOrDefaultAsync(dc => dc.Id == id);
        }

        public async Task AddAsync(DeviceCategories category)
        {
            context.DeviceCategories.Add(category);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DeviceCategories category)
        {
            context.DeviceCategories.Update(category);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await context.DeviceCategories.FindAsync(id);
            if (category != null)
            {
                context.DeviceCategories.Remove(category);
                await context.SaveChangesAsync();
            }
        }

        public async Task<List<PropertyItems>> GetPropertiesForCategoryAsync(int categoryId)
        {
            var category = await context.DeviceCategories
                .Include(dc => dc.PropertyItems)
                .FirstOrDefaultAsync(dc => dc.Id == categoryId);

            return category?.PropertyItems ?? new List<PropertyItems>();
        }
    }
}
