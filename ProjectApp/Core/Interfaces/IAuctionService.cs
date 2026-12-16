namespace ProjectApp.Core.Interfaces;

// Definierar gränsen mellan business layer och presentation layer

public interface IAuctionService
{
    Auction GetById(int id);
    
    List<Auction> GetAllActiveAuctions();
    
    void AddAuction(string username, string title, string description, float startprice, DateTime endTime);

    public bool UpdateDescription(int id, string userName, string description);

    public void AddBid(int id, string userName, float amount);
    
    List<Auction> GetActiveBiddedAuctions(string userName);
    List<Auction> GetWonAuctions(string userName);

    Auction GetAuctionNoBids(int id);
   




}