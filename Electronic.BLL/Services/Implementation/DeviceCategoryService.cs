

using Electronic.BLL.DTOs;
using Electronic.BLL.Services.Abstract;
using Electronic.DAL.Repository.Abstraction;

namespace Electronic.BLL.Services.Implementation;

public class DeviceCategoryService(IDeviceCategoryRepository repo) : IDeviceCategoryService
{
    public async Task<List<DeviceCategoryDTO>> GetAllCategoriesAsync()
    {
        var categories = await repo.GetAllAsync();

        return categories.Select(c => new DeviceCategoryDTO
        {
            Id = c.Id,
            CategoryName = c.CategoryName,
            Properties = c.PropertyItems.Select(p => new PropertyItemDTO
            {
                Id = p.Id,
                PropertiesDescription = p.PropertiesDescription
            }).ToList()
        }).ToList();
    }

    public async Task<DeviceCategoryDTO?> GetByIdAsync(int id)
    {
        var c = await repo.GetByIdAsync(id);
        if (c == null) return null;

        return new DeviceCategoryDTO
        {
            Id = c.Id,
            CategoryName = c.CategoryName,
            Properties = c.PropertyItems.Select(p => new PropertyItemDTO
            {
                Id = p.Id,
                PropertiesDescription = p.PropertiesDescription
            }).ToList()
        };
    }
}