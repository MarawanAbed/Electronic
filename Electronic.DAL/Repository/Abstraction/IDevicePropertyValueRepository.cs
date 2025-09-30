using Electronic.DAL.Entities;

namespace Electronic.DAL.Repository.Abstraction;



    public interface IDevicePropertyValueRepository
    {
        Task<List<DevicePropertyValue>> GetAllAsync();
        Task<DevicePropertyValue?> GetByIdAsync(int id);
        Task AddAsync(DevicePropertyValue value);
        Task UpdateAsync(DevicePropertyValue value);
        Task DeleteAsync(int id);

        Task<List<DevicePropertyValue>> GetByDeviceIdAsync(int deviceId);
        Task<List<DevicePropertyValue>> GetByPropertyItemIdAsync(int propertyItemId);
    }

