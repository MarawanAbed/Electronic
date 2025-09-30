

namespace Electronic.DAL.Entities
{
    public class Devices
    {
        public int Id { get; set; }
        public string DeviceName { get; set; } = string.Empty;
        public DateTime AcquisitionDate { get; set; }
        public string Memo { get; set; } = string.Empty;

        public int DeviceCategoryId { get; set; }
        public DeviceCategories DeviceCategory { get; set; } = null!;

        public List<DevicePropertyValue> DevicePropertyValues { get; set; } = [];
    }
}
