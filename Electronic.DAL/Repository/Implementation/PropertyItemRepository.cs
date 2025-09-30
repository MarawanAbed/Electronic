using Electronic.DAL.Context;
using Electronic.DAL.Entities;
using Electronic.DAL.Repository.Abstraction;
using Microsoft.EntityFrameworkCore;
using System;

namespace Electronic.DAL.Repository.Implementation
{
    public class PropertyItemRepository(ApplicationDbContext context) : IPropertyItemRepository
    {
        public async Task<List<PropertyItems>> GetAllAsync()
        {
            return await context.PropertyItems
                .Include(p => p.DeviceCategories)
                .ToListAsync();
        }

        public async Task<PropertyItems?> GetByIdAsync(int id)
        {
            return await context.PropertyItems
                .Include(p => p.DeviceCategories)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(PropertyItems property)
        {
            context.PropertyItems.Add(property);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PropertyItems property)
        {
            context.PropertyItems.Update(property);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var property = await context.PropertyItems.FindAsync(id);
            if (property != null)
            {
                context.PropertyItems.Remove(property);
                await context.SaveChangesAsync();
            }
        }
    }
}
