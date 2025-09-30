

using Electronic.DAL.Entities;

namespace Electronic.DAL.Repository.Abstraction;

public interface IDeviceCategoryRepository
{
    Task<List<DeviceCategories>> GetAllAsync();
    Task<DeviceCategories?> GetByIdAsync(int id);
    Task AddAsync(DeviceCategories category);
    Task UpdateAsync(DeviceCategories category);
    Task DeleteAsync(int id);

    Task<List<PropertyItems>> GetPropertiesForCategoryAsync(int categoryId);
}