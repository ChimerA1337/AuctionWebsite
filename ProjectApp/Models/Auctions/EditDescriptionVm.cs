using System.ComponentModel.DataAnnotations;

namespace ProjectApp.Models;

public class EditDescriptionVm
{
    [Required]
    [StringLength(256)]
    public string Description { get; set; } = "";
}