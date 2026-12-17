namespace DevTracker.Data;

public interface IRepository<T>
{
    List<T> GetAll();
    void Insert(T item);
    void Update(T item);
    void Delete(int id);
}
