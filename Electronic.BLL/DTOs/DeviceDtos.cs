

namespace Electronic.BLL.DTOs;

public class DeviceDTO
{
    public int Id { get; set; }
    public string DeviceName { get; set; } = string.Empty;
    public DateTime AcquisitionDate { get; set; }
    public string Memo { get; set; } = string.Empty;

    public int DeviceCategoryId { get; set; }
    public string DeviceCategoryName { get; set; } = string.Empty;

    public List<DevicePropertyValueDTO> PropertyValues { get; set; } = [];
}