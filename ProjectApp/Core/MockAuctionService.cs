using ProjectApp.Core.Interfaces;

namespace ProjectApp.Core;

public class MockAuctionService
{
    public List<Auction> GetAllByUserName(string userName)
    {
        // Not implemented for mock
        return new List<Auction>();
    }
    public List<Auction> GetAllActiveAuctions()
    {
        return _auctions
            .Where(a => a.IsActive())
            .OrderBy(a => a.EndTime)
            .ToList();
    }

    public List<Auction> GetActiveBiddedAuction(string username)
    {
        return _auctions
            .Where(a => a.IsActive() &&
                        a.Bids.Any(b => b.UserName == username))
            .OrderBy(a => a.EndTime)
            .ToList();
    }

    public Auction GetById(int id)
    {
        return _auctions.First(a => a.Id == id && a.IsActive());
    }

    public void Add(string username, string title, float startprice)
    {
        throw new NotImplementedException("MockAuctionService.addAuction");
    }

    private static readonly List<Auction> _auctions = new();

    // C# style static initializer
    static MockAuctionService()
    {
        Auction a1 = new Auction(
            1, "Gaming PC", "RTX 4070, 32GB RAM",
            "alice", 5000f, DateTime.Now.AddDays(3));

        Auction a2 = new Auction(
            2, "Bicycle", "Mountain bike",
            "bob", 1000f, DateTime.Now.AddDays(1));

        Auction a3 = new Auction(
            3, "Monitor", "144Hz gaming monitor",
            "charlie", 800f, DateTime.Now.AddDays(-1));

        a1.AddBid(new Bid("bob", 5500f));
        a1.AddBid(new Bid("charlie", 6000f));

        a2.AddBid(new Bid("alice", 1200f));

        _auctions.Add(a1);
        _auctions.Add(a2);
        _auctions.Add(a3);
    }
}