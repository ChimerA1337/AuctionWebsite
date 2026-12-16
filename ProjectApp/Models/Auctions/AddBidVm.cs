using System.ComponentModel.DataAnnotations;

namespace ProjectApp.Models;

public class AddBidVm
{
    public float HighestBid { get; set;  }
    
    [Required]
    public float? Amount { get; set; }
}