namespace ProjectApp.Core;

public class Auction
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string UserName { get; set; }
    public float StartingPrice { get; set; }
    public DateTime EndTime { get; set; }

    private List<Bid> _bids = new();
    public IEnumerable<Bid> Bids => _bids;
    
    public float HighestBid => _bids.Any()
        ? Math.Max(_bids.Max(b => b.Amount), StartingPrice)
        : StartingPrice;

    public Auction(string name, string description, string username, float startingPrice, DateTime endTime)
    {
        Name = name;
        Description = description;
        UserName = username;
        StartingPrice = startingPrice;
        EndTime = endTime;
    }

    public Auction(int id, string name, string description, string username, float startingPrice, DateTime endTime)
    {
        Id = id;
        Name = name;
        Description = description;
        UserName = username;
        StartingPrice = startingPrice;
        EndTime = endTime;
    }

    // Tom konstruktor
    public Auction() { }

    // Lägg till ett bud
    public void AddBid(Bid newBid)
    {
        if (!IsActive())
            throw new InvalidOperationException("Auction has ended");

        if (newBid.UserName == UserName)
            throw new InvalidOperationException("Cannot bid on own auction");

        float highestBid = _bids.Any()
            ? _bids.Max(b => b.Amount)
            : StartingPrice;

        if (newBid.Amount <= Math.Max(highestBid, StartingPrice))
            throw new InvalidOperationException("Bid is too low");

        _bids.Add(newBid);
    }
    
    // Ladda in ett bud från databasen (Om ett bud redan är på databasen så behövs det inte checkas igen om det är lagligt)
    public void LoadBid(Bid bid) => _bids.Add(bid);

    // Kontrollera om auktionen pågår
    public bool IsActive()
    {
        return DateTime.Now < EndTime;
    }

    // Ändra beskrivningen
    public void UpdateDescription(string description, string username)
    {
        if (UserName != username)
            throw new UnauthorizedAccessException();

        Description = description;
    }
}