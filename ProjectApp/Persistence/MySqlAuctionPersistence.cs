using System.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ProjectApp.Core;
using ProjectApp.Core.Interfaces;

namespace ProjectApp.Persistence;

public class MySqlAuctionPersistence : IAuctionPersistence
{
    private readonly AuctionDbContext _dbContext;
    private readonly IRepository<AuctionDb> _auctionRepository;
    private readonly IRepository<BidDb> _bidRepository;
    private readonly IMapper _mapper;

    public MySqlAuctionPersistence(
        AuctionDbContext dbContext,
        IRepository<AuctionDb> auctionRepository,
        IRepository<BidDb> bidRepository,
        IMapper mapper)
    {
        _dbContext = dbContext;
        _auctionRepository = auctionRepository;
        _bidRepository = bidRepository;
        _mapper = mapper;
    }

    public Auction GetById(int id)
    {
        AuctionDb? auctionDb = _dbContext.AuctionDbs
            .Include(a => a.BidDbs)
            .FirstOrDefault(a => a.Id == id);

        if (auctionDb == null)
            throw new DataException("Auction not found");

        Auction auction = _mapper.Map<Auction>(auctionDb);
        foreach (BidDb bidDb in auctionDb.BidDbs)
            auction.LoadBid(_mapper.Map<Bid>(bidDb));

        return auction;
    }

    public List<Auction> GetAllActiveAuctions()
    {
        DateTime now = DateTime.Now;
        var auctionDbs = _dbContext.AuctionDbs
            .Where(a => a.EndTime > now)
            .OrderBy(a => a.EndTime)
            .Include(a => a.BidDbs
                .OrderByDescending(b => b.Amount)
                .Take(1))
            .ToList();

        return MapAuctions(auctionDbs);
    }

    public void Save(Auction auction)
    {
        _auctionRepository.Add(_mapper.Map<AuctionDb>(auction));
    }

    public void UpdateDescription(Auction auction)
    {
        AuctionDb? auctionDb = _auctionRepository.GetById(auction.Id);
        if (auctionDb == null)
            throw new DataException("Auction not found");

        auctionDb.Description = auction.Description;
        _auctionRepository.Update(auctionDb);
    }

    public void SaveBid(Auction auction, Bid bid)
    {
        var bidDb = new BidDb
        {
            AuctionId = auction.Id,
            UserName = bid.UserName,
            Amount = bid.Amount,
            CreatedAt = bid.CreatedAt
        };

        _bidRepository.Add(bidDb);
    }

    public List<Auction> GetActiveBiddedAuctions(string userName)
    {
        DateTime now = DateTime.Now;
        var auctionDbs = _dbContext.AuctionDbs
            .Where(a => a.EndTime > now)
            .Where(a => a.BidDbs.Any(b => b.UserName == userName))
            .OrderBy(a => a.EndTime)
            .Include(a => a.BidDbs
                .OrderByDescending(b => b.Amount)
                .Take(1))
            .ToList();

        return MapAuctions(auctionDbs);
    }

    public List<Auction> GetWonAuctions(string userName)
    {
        DateTime now = DateTime.Now;
        var auctionDbs = _dbContext.AuctionDbs
            .Where(a => a.EndTime <= now)
            .Where(a => a.BidDbs
                .OrderByDescending(b => b.Amount)
                .Select(b => b.UserName)
                .FirstOrDefault() == userName)
            .OrderByDescending(a => a.EndTime)
            .Include(a => a.BidDbs
                .OrderByDescending(b => b.Amount)
                .Take(1))
            .ToList();

        return MapAuctions(auctionDbs);
    }

    public Auction GetAuctionNoBids(int id)
    {
        AuctionDb? auctionDb = _auctionRepository.GetById(id);
        if (auctionDb == null)
            throw new DataException("Auction not found");

        return _mapper.Map<Auction>(auctionDb);
    }

    private List<Auction> MapAuctions(List<AuctionDb> auctionDbs)
    {
        List<Auction> result = new();
        foreach (AuctionDb auctionDb in auctionDbs)
        {
            Auction auction = _mapper.Map<Auction>(auctionDb);
            foreach (BidDb bidDb in auctionDb.BidDbs)
                auction.LoadBid(_mapper.Map<Bid>(bidDb));

            result.Add(auction);
        }

        return result;
    }
}
