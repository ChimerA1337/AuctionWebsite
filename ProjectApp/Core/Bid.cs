namespace ProjectApp.Core;

public class Bid
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public float Amount { get; set; }

    private DateTime _createdAt;
    public DateTime CreatedAt { get => _createdAt; }

    // Skapa nytt bud
    public Bid(string userName, float amount)
    {
        UserName = userName;
        Amount = amount;
        _createdAt = DateTime.Now;
    }

    // Återskapa ett befintligt bud
    public Bid(int id, string userName, float amount, DateTime createdAt)
    {
        Id = id;
        UserName = userName;
        Amount = amount;
        _createdAt = createdAt;
    }

    public Bid() { }

    public override string ToString()
    {
        return $"{Id}: {UserName} - {Amount} kr";
    }
}