using Electronic.DAL.Entities;

namespace Electronic.DAL.Repository.Abstraction;


public interface IPropertyItemRepository
{
    Task<List<PropertyItems>> GetAllAsync();
    Task<PropertyItems?> GetByIdAsync(int id);
    Task AddAsync(PropertyItems property);
    Task UpdateAsync(PropertyItems property);
    Task DeleteAsync(int id);
}
