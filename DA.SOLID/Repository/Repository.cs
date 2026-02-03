using DT.SOLID;

namespace DA.SOLID.Repository
{
    public class Repository
    {
        public string Save(Product value, string type)
        {
            if (type == "sql")
               return "Guardado en SQL el producto: " + value.Name;
            else if (type == "file")
                return "Guardado en archivo el producto: " + value.Name;
            return "no permitido";
        }

        public void Delete(int id)
        {
            throw new Exception("El producto no puede ser eliminado");
        }
    }

    
}
