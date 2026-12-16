using System.ComponentModel.DataAnnotations;

namespace ProjectApp.Persistence;

public class AuctionDb
{
    [Key] public int Id { get; set; }
    [Required] [MaxLength(128)] public string Name { get; set; }
    [Required] [MaxLength(256)] public string Description { get; set; }
    [Required] [MaxLength(128)] public string UserName { get; set; }
    [Required] public float StartingPrice { get; set; }
    [Required] [DataType(DataType.DateTime)] public DateTime EndTime { get; set; }
    
    // Navigation Property
    public List<BidDb> BidDbs { get; set; } = new List<BidDb>();
}