

namespace Electronic.BLL.DTOs;

public class DevicePropertyValueDTO
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public int PropertyItemId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}