using System.ComponentModel.DataAnnotations;

namespace ProjectApp.Models;

public class CreateAuctionVm
{
    [Required]
    [StringLength(128, ErrorMessage = "Max length of 128 characters exceeded.")]
    public string? Title { get; set; }
    
    [Required(ErrorMessage = "A starting price is required.")]
    [Range(0.00, float.MaxValue, ErrorMessage = "Starting price must be positive.")]
    public float? StartingPrice { get; set; }
    public string Description { get; set; } = "";
    // Will default to seven days from the current DateTime.
    [Required(ErrorMessage = "The end date must be later than the current time and date.")]
    public DateTime EndTime { get; set; } = DateTime.Now.AddDays(7);
}