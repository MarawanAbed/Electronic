

using Electronic.BLL.DTOs;
using Electronic.BLL.Services.Abstract;
using Electronic.DAL.Entities;
using Electronic.DAL.Repository.Abstraction;

namespace Electronic.BLL.Services.Implementation;

public class DevicePropertyValueService(IDevicePropertyValueRepository repo) : IDevicePropertyValueService
{
    public async Task<List<DevicePropertyValueDTO>> GetByDeviceIdAsync(int deviceId)
    {
        var values = await repo.GetByDeviceIdAsync(deviceId);

        return values.Select(v => new DevicePropertyValueDTO
        {
            PropertyItemId = v.PropertyItemId,
            PropertyName = v.PropertyItem.PropertiesDescription,
            Value = v.Value
        }).ToList();
    }

    public async Task<DevicePropertyValueDTO?> GetByIdAsync(int id)
    {
        var v = await repo.GetByIdAsync(id);
        if (v == null) return null;

        return new DevicePropertyValueDTO
        {
            PropertyItemId = v.PropertyItemId,
            PropertyName = v.PropertyItem.PropertiesDescription,
            Value = v.Value
        };
    }

    public async Task AddAsync(DevicePropertyValueDTO dto)
    {
        var entity = new DevicePropertyValue
        {
            DeviceId = dto.DeviceId, 
            PropertyItemId = dto.PropertyItemId,
            Value = dto.Value
        };

        await repo.AddAsync(entity);
    }

    public async Task UpdateAsync(DevicePropertyValueDTO dto)
    {
        var existing = await repo.GetByIdAsync(dto.Id); 
        if (existing != null)
        {
            existing.Value = dto.Value;
            await repo.UpdateAsync(existing);
        }
    }

    public async Task DeleteAsync(int id)
    {
        await repo.DeleteAsync(id);
    }
}