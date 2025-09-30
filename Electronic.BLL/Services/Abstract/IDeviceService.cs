using Electronic.BLL.DTOs;


namespace Electronic.BLL.Services.Abstract;

public interface IDeviceService
{
    Task<List<DeviceDTO>> GetAllDevicesAsync();
    Task<DeviceDTO?> GetDeviceByIdAsync(int id);
    Task AddDeviceAsync(DeviceDTO deviceDto);
    Task UpdateDeviceAsync(DeviceDTO deviceDto);
    Task DeleteDeviceAsync(int id);
}
