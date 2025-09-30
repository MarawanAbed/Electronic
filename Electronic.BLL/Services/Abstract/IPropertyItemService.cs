

using Electronic.BLL.DTOs;

namespace Electronic.BLL.Services.Abstract;

public interface IPropertyItemService
{
    Task<List<PropertyItemDTO>> GetAllAsync();
    Task<PropertyItemDTO?> GetByIdAsync(int id);
}