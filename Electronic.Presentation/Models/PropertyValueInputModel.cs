using System.ComponentModel.DataAnnotations;

namespace Electronic.Presentation.Models;

public class PropertyValueInputModel
{
    public int PropertyItemId { get; set; }
    public string PropertyName { get; set; } = string.Empty;

    [Required]
    public string Value { get; set; } = string.Empty;
}