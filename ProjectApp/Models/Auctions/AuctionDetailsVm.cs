using System.ComponentModel.DataAnnotations;
using ProjectApp.Core;

namespace ProjectApp.Models;

public class AuctionDetailsVm
{
    [ScaffoldColumn(false)]
    public int Id { get; set; }

    public string Name { get; set; }
    public string Description { get; set; }
    public string UserName { get; set; }

    [Display(Name = "Starting price")]
    public float StartingPrice { get; set; }

    [Display(Name = "Highest bid")]
    public float HighestBid { get; set; }

    [Display(Name = "End date")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
    public DateTime EndTime { get; set; }

    public bool IsActive { get; set; }

    public List<BidVm> BidVMs { get; set; } = new();

    public static AuctionDetailsVm FromAuction(Auction auction)
    {
        var detailsVM = new AuctionDetailsVm()
        {
            Id = auction.Id,
            Name = auction.Name,
            Description = auction.Description,
            UserName = auction.UserName,
            StartingPrice = auction.StartingPrice,
            HighestBid = auction.HighestBid,
            EndTime = auction.EndTime,
            IsActive = auction.IsActive()
        };

        foreach (var bid in auction.Bids.OrderByDescending(b => b.Amount))
        {
            detailsVM.BidVMs.Add(BidVm.FromBid(bid));
        }

        return detailsVM;
    }
}