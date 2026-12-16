namespace ProjectApp.Core.Interfaces;

// Definierar gränsen mellan business layer och data layer

public interface IAuctionPersistence
{
    List<Auction> GetAllActiveAuctions();
    Auction GetById(int id);
    void Save(Auction auction);
    
    void UpdateDescription(Auction auction);
    
    void SaveBid(Auction auction, Bid bid);
    
    List<Auction> GetActiveBiddedAuctions(string userName);
    List<Auction> GetWonAuctions(string userName);
    
    Auction GetAuctionNoBids(int id);
}