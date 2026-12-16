using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectApp.Persistence;

public class BidDb
{
    [Key] public int Id { get; set; }
    [Required] public float Amount { get; set; }
    [Required] [MaxLength(128)] public string UserName { get; set; }
    [Required] [DataType(DataType.DateTime)] public DateTime CreatedAt { get; set; }
    
    // FK and Navigation Property
    [ForeignKey("AuctionId")]
    public AuctionDb AuctionDb { get; set; }
    public int AuctionId { get; set; }
}