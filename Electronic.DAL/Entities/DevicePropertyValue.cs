

namespace Electronic.DAL.Entities;


public class DevicePropertyValue
{
    public int Id { get; set; }

    public int DeviceId { get; set; }
    public Devices Device { get; set; } = null!;

    public int PropertyItemId { get; set; }
    public PropertyItems PropertyItem { get; set; } = null!;

    public string Value { get; set; } = string.Empty;
}
