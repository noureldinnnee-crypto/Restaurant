using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.BLL.Interface
{
    public interface IGenericRepository<T>
    {
        int Add(T entity);
        int Update(T entity);
        int Delete(T entity);
        T GetById(int id);
        List<T> GetAll();
    }
}
