using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.BusinessLayer.Abstract
{
    public interface IGenericService<T> where T : class
    {
        void TAdd(T entity);

        void TDelete(int ID);

        void TUpdate(T entity);

        List<T> TGetAll();

        T TGetById(int ID);
    }
}
