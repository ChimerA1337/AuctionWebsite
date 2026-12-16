namespace ProjectApp.Persistence;

public interface IRepository<T> where T : class
{
    public void Add(T entity);
    public void Update(T entity);
    public T? GetById(int id);
    public List<T> GetAll();
}
