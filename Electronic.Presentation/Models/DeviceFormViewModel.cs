using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Electronic.Presentation.Models;

public class DeviceFormViewModel
{
    public int Id { get; set; }

    [Required]
    public string DeviceName { get; set; } = string.Empty;

    [Required]
    public DateTime AcquisitionDate { get; set; }

    public string Memo { get; set; } = string.Empty;

    [Required]
    public int DeviceCategoryId { get; set; }

    public List<SelectListItem> Categories { get; set; } = [];

    public List<PropertyValueInputModel> PropertyValues { get; set; } = [];
}