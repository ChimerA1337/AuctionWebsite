using ProjectApp.Core;

namespace ProjectApp.Models;

public class BidVm
{
    public string UserName { get; set; }
    public float Amount { get; set; }
    public DateTime CreatedAt { get; set; }

    public static BidVm FromBid(Bid bid)
    {
        return new BidVm()
        {
            UserName = bid.UserName,
            Amount = bid.Amount,
            CreatedAt = bid.CreatedAt
        };
    }
}