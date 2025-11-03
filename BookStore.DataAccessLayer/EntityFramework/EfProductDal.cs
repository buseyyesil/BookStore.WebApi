using BookStore.DataAccessLayer.Abstract;
using BookStore.DataAccessLayer.Context;
using BookStore.DataAccessLayer.Repositories;
using BookStore.EntityLayer.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.DataAccessLayer.EntityFramework
{
    public class EfProductDal : GenericRepository<Product>, IProductDal
    {
        public EfProductDal(BookStoreContext context) : base(context)
        {
        }

        public int GetProductCount()
        {
            var context = new BookStoreContext();
            int value = context.Products.Count();
            return value;
        }

        public List<Product> GetLastFourBooks()
        {
            var context = new BookStoreContext();
            return context.Products
                .OrderByDescending(x => x.ProductId)
                .Take(4)
                .ToList();
        }

        public Product GetRandomBook() // YENİ EKLENEN
        {
            var context = new BookStoreContext();
            var random = new Random();
            var products = context.Products.ToList();

            if (products.Any())
            {
                var randomIndex = random.Next(products.Count);
                return products[randomIndex];
            }

            return null;
        }
    }
}