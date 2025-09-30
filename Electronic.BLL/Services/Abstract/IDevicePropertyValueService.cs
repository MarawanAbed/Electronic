

using Electronic.BLL.DTOs;

namespace Electronic.BLL.Services.Abstract;

public interface IDevicePropertyValueService
{
    Task<List<DevicePropertyValueDTO>> GetByDeviceIdAsync(int deviceId);
    Task AddAsync(DevicePropertyValueDTO dto);
    Task UpdateAsync(DevicePropertyValueDTO dto);
    Task DeleteAsync(int id);
}