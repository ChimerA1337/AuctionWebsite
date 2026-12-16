using Microsoft.EntityFrameworkCore;

namespace ProjectApp.Persistence;

public class AuctionDbContext : DbContext
{
    public AuctionDbContext(DbContextOptions<AuctionDbContext> options) : base(options) { }
    
    public DbSet<BidDb> BidDbs { get; set; }
    public DbSet<AuctionDb> AuctionDbs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        AuctionDb auctionDb = new AuctionDb()
        {
            Id = -1,
            Name = "Test Auction",
            Description = "Some test data",
            UserName = "alice",
            StartingPrice = (float) 1.99,
            EndTime = DateTime.Now.AddDays(7),
            BidDbs = new List<BidDb>()
        };
        modelBuilder.Entity<AuctionDb>().HasData(auctionDb);

        BidDb bidDb1 = new BidDb()
        {
            Id = -1,
            Amount = (float) 7.51,
            UserName = "bob",
            CreatedAt = DateTime.Now,
            AuctionId = -1
        };
        BidDb bidDb2 = new BidDb()
        {
            Id = -2,
            Amount = (float) 7.81,
            UserName = "charlie",
            CreatedAt = DateTime.Now.AddHours(1),
            AuctionId = -1
        };
        modelBuilder.Entity<BidDb>().HasData(bidDb1);
        modelBuilder.Entity<BidDb>().HasData(bidDb2);
    }
}