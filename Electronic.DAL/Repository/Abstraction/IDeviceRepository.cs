using Electronic.DAL.Entities;

namespace Electronic.DAL.Repository.Abstraction;

public interface IDeviceRepository
{

    Task<List<Devices>> GetAllAsync();
    Task<Devices?> GetByIdAsync(int id);
    Task AddAsync(Devices device);
    Task UpdateAsync(Devices device);
    Task DeleteAsync(int id);

    Task<List<DevicePropertyValue>> GetPropertyValuesAsync(int deviceId);

}