


namespace Electronic.DAL.Entities
{
    public class PropertyItems
    {
        public int Id { get; set; }
        public string PropertiesDescription { get; set; } = string.Empty;

        public List<DevicePropertyValue> DevicePropertyValues { get; set; } = [];
        public List<DeviceCategories> DeviceCategories { get; set; } = [];
    }
}
