using BookStore.BusinessLayer.Abstract;
using BookStore.DataAccessLayer.Abstract;
using BookStore.EntityLayer.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.BusinessLayer.Concrete
{
    public class ProductManager:IProductService
    {
        private readonly IProductDal _productDal;

        public ProductManager(IProductDal productDal)
        {
            _productDal = productDal;
        }

        public void TAdd(Product entity)
        {
            _productDal.Add(entity);
        }

        public void TDelete(int ID)
        {
            _productDal.Delete(ID);
        }

        public List<Product> TGetAll()
        {
            return _productDal.GetAll();    
        }

        public Product TGetById(int ID)
        {
            return _productDal.GetById(ID);
        }

        public int TGetProductCount()
        {
            return _productDal.GetProductCount();
        }

        public List<Product> TGetLastFourBooks() 
        {
            return _productDal.GetLastFourBooks();
        }
        public Product TGetRandomBook() 
        {
            return _productDal.GetRandomBook();
        }
        public void TUpdate(Product entity)
        {
            _productDal.Update(entity);
        }
    }
}
