

using Electronic.BLL.DTOs;

namespace Electronic.BLL.Services.Abstract;

public interface IDeviceCategoryService
{
    Task<List<DeviceCategoryDTO>> GetAllCategoriesAsync();
    Task<DeviceCategoryDTO?> GetByIdAsync(int id);
}