

using Electronic.BLL.DTOs;
using Electronic.BLL.Services.Abstract;
using Electronic.DAL.Repository.Abstraction;

namespace Electronic.BLL.Services.Implementation;

public class PropertyItemService(IPropertyItemRepository repo) : IPropertyItemService
{
    public async Task<List<PropertyItemDTO>> GetAllAsync()
    {
        var items = await repo.GetAllAsync();

        return items.Select(p => new PropertyItemDTO
        {
            Id = p.Id,
            PropertiesDescription = p.PropertiesDescription
        }).ToList();
    }

    public async Task<PropertyItemDTO?> GetByIdAsync(int id)
    {
        var p = await repo.GetByIdAsync(id);
        if (p == null) return null;

        return new PropertyItemDTO
        {
            Id = p.Id,
            PropertiesDescription = p.PropertiesDescription
        };
    }
}