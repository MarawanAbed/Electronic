
using Electronic.BLL.DTOs;
using Electronic.BLL.Services.Abstract;
using Electronic.DAL.Entities;
using Electronic.DAL.Repository.Abstraction;

namespace Electronic.BLL.Services.Implementation;

public class DeviceService(IDeviceRepository deviceRepo) : IDeviceService
{
    public async Task<List<DeviceDTO>> GetAllDevicesAsync()
    {
        var devices = await deviceRepo.GetAllAsync();

        return devices.Select(d => new DeviceDTO
        {
            Id = d.Id,
            DeviceName = d.DeviceName,
            AcquisitionDate = d.AcquisitionDate,
            Memo = d.Memo,
            DeviceCategoryId = d.DeviceCategoryId,
            DeviceCategoryName = d.DeviceCategory.CategoryName,
            PropertyValues = d.DevicePropertyValues.Select(v => new DevicePropertyValueDTO
            {
                PropertyItemId = v.PropertyItemId,
                PropertyName = v.PropertyItem.PropertiesDescription,
                Value = v.Value
            }).ToList()
        }).ToList();
    }

    public async Task<DeviceDTO?> GetDeviceByIdAsync(int id)
    {
        var d = await deviceRepo.GetByIdAsync(id);
        if (d == null) return null;

        return new DeviceDTO
        {
            Id = d.Id,
            DeviceName = d.DeviceName,
            AcquisitionDate = d.AcquisitionDate,
            Memo = d.Memo,
            DeviceCategoryId = d.DeviceCategoryId,
            DeviceCategoryName = d.DeviceCategory.CategoryName,
            PropertyValues = d.DevicePropertyValues.Select(v => new DevicePropertyValueDTO
            {
                PropertyItemId = v.PropertyItemId,
                PropertyName = v.PropertyItem.PropertiesDescription,
                Value = v.Value
            }).ToList()
        };
    }

    public async Task AddDeviceAsync(DeviceDTO dto)
    {
        var device = new Devices
        {
            DeviceName = dto.DeviceName,
            AcquisitionDate = dto.AcquisitionDate,
            Memo = dto.Memo,
            DeviceCategoryId = dto.DeviceCategoryId,
            DevicePropertyValues = dto.PropertyValues.Select(v => new DevicePropertyValue
            {
                PropertyItemId = v.PropertyItemId,
                Value = v.Value
            }).ToList()
        };

        await deviceRepo.AddAsync(device);
    }

    public async Task UpdateDeviceAsync(DeviceDTO dto)
    {
        var device = new Devices
        {
            Id = dto.Id,
            DeviceName = dto.DeviceName,
            AcquisitionDate = dto.AcquisitionDate,
            Memo = dto.Memo,
            DeviceCategoryId = dto.DeviceCategoryId,
            DevicePropertyValues = dto.PropertyValues.Select(v => new DevicePropertyValue
            {
                PropertyItemId = v.PropertyItemId,
                Value = v.Value
            }).ToList()
        };

        await deviceRepo.UpdateAsync(device);
    }

    public async Task DeleteDeviceAsync(int id)
    {
        await deviceRepo.DeleteAsync(id);
    }
}