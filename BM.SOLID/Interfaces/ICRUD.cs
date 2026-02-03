namespace BM.SOLID.Interfaces
{
    public interface ICRUD<T>
    {
        string Create(T value);
        bool Update(T value);
        List<T> Get();
        void Delete(int id);
    }
}
