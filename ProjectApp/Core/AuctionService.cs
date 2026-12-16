using System.Data;
using ProjectApp.Core.Interfaces;
namespace ProjectApp.Core;

public class AuctionService : IAuctionService
{
    private readonly IAuctionPersistence _auctionPersistence;

    public AuctionService(IAuctionPersistence auctionPersistence)
    {
        _auctionPersistence = auctionPersistence;
    }
    
    public Auction GetById(int id)
    {
        Auction auction = _auctionPersistence.GetById(id);
        return auction;
    }
    
    public List<Auction> GetAllActiveAuctions()
    {
        List<Auction> auctions = _auctionPersistence.GetAllActiveAuctions();
        return auctions;
    }
    
    public void AddAuction(string username, string title, string description, float startprice, DateTime endTime)
    {
        if(username == null) throw new DataException("username missing.");
        if(title == null || title.Length > 128) throw new DataException("title too long.");
        if(startprice < 0) throw new DataException("Starting bid has to be positive.");
        if (endTime < DateTime.Now) throw new DataException("The date and time has to be later than the current date and time.");

        Auction auction = new Auction(
            title,
            description,
            username, 
            startprice, 
            endTime
            );
        _auctionPersistence.Save(auction);
    }
    
    public bool UpdateDescription(int id, string userName, string description)
    {
        Auction auction = _auctionPersistence.GetAuctionNoBids(id);
        
        if (auction == null || auction.UserName != userName)
            return false;

        auction.Description = description;
        _auctionPersistence.UpdateDescription(auction);
        return true;
    }
    
    public void AddBid(int id, string userName, float amount)
    {
        Auction auction = _auctionPersistence.GetById(id);

        Bid bid = new Bid(userName, amount);

        auction.AddBid(bid);

        _auctionPersistence.SaveBid(auction, bid);
    }
    
    public List<Auction> GetActiveBiddedAuctions(string userName)
    {
        return _auctionPersistence.GetActiveBiddedAuctions(userName);
    }
    
    public List<Auction> GetWonAuctions(string userName)
    {
        return _auctionPersistence.GetWonAuctions(userName);
    }
    
    public Auction GetAuctionNoBids(int id)
    {
        return _auctionPersistence.GetAuctionNoBids(id);
    }
    
    
    
    
    /* public List<Auction> GetActiveBiddedAuction(string username)
    {

    }*/
}