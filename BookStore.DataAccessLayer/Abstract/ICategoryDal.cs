using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookStore.EntityLayer.Concreate;

namespace BookStore.DataAccessLayer.Abstract
{
    public interface ICategoryDal:IGenericDal<Category> // sadece kategoriye özgü olan hiçbir entity ilgilendirmeyen metot (içinde polisiye yazan kategorilerin sayısını getiren metot)
    {
    }
}
