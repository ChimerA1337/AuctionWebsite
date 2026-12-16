using System.ComponentModel.DataAnnotations;
using ProjectApp.Core;

namespace ProjectApp.Models;

public class AuctionVm
{
    [ScaffoldColumn(false)]
    public int Id { get; set; }
    public string Name { get; set; }
    public string UserName { get; set; }
    [Display(Name = "Starting price")]
    public float StartingPrice { get; set; }
    public float HighestBid { get; set; }
    [Display(Name = "End date")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
    public DateTime EndTime { get; set; }

    public bool IsActive { get; set; }

    public static AuctionVm FromAuction(Auction auction)
    {
        return new AuctionVm()
        {
            Id = auction.Id,
            Name = auction.Name,
            UserName = auction.UserName,
            StartingPrice = auction.StartingPrice,
            EndTime = auction.EndTime,
            IsActive = auction.IsActive(),
            HighestBid = auction.HighestBid
        };
    }
}