

namespace Electronic.BLL.DTOs;

public class DeviceCategoryDTO
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    public List<PropertyItemDTO> Properties { get; set; } = [];
}
