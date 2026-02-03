using BM.SOLID.Interfaces;
using DA.SOLID.Repository;
using DT.SOLID;

namespace BM.SOLID.Services
{
    public class ProductService : ICRUD<Product>
    {

        public string Create(Product value)
        {
            Repository repo = new Repository();
            string bd = repo.Save(value, "sql");
            string file = repo.Save(value, "file");
            return bd + ", " + file;
        }

        public void Delete(int id)
        {
            Repository repo = new Repository();
            repo.Delete(id);
        }

        public List<Product> Get()
        {
            throw new NotImplementedException();
        }

        public bool Update(Product value)
        {
            throw new NotImplementedException();
        }
    }
}
