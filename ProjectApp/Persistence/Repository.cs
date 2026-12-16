using Microsoft.EntityFrameworkCore;

namespace ProjectApp.Persistence;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AuctionDbContext _context;
    private DbSet<T> Entity => _context.Set<T>();

    public Repository(AuctionDbContext context)
    {
        _context = context;
    }

    public void Add(T entity)
    {
        Entity.Add(entity);
        _context.SaveChanges();
    }

    public void Update(T entity)
    {
        Entity.Update(entity);
        _context.SaveChanges();
    }

    public T? GetById(int id)
    {
        return _context.Find<T>(id);
    }

    public List<T> GetAll()
    {
        return Entity.ToList();
    }
}
