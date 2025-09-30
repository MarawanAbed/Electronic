namespace Electronic.Presentation.Models;

public class DeviceDetailsViewModel
{
    public int Id { get; set; }
    public string DeviceName { get; set; } = string.Empty;
    public DateTime AcquisitionDate { get; set; }
    public string Memo { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;

    public List<PropertyValueDisplayModel> PropertyValues { get; set; } = [];
}