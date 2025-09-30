
namespace Electronic.DAL.Entities
{
    public class DeviceCategories
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public List<Devices> Devices { get; set; } = [];
        public List<PropertyItems> PropertyItems { get; set; } = [];
    }
}
