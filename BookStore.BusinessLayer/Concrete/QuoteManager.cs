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
    public class QuoteManager : IQuoteService
    {
        private readonly IQuoteDal _quoteDal;

        public QuoteManager(IQuoteDal quoteDal)
        {
            _quoteDal = quoteDal;
        }

        public void TAdd(Quote entity)
        {
            _quoteDal.Add(entity);
        }

        public void TDelete(int ID)
        {
            _quoteDal.Delete(ID);
        }

        public List<Quote> TGetAll()
        {
            return _quoteDal.GetAll();
        }

        public Quote TGetById(int ID)
        {
            return _quoteDal.GetById(ID);
        }

        public Quote TGetLastQuote()
        {
            return _quoteDal.GetLastQuote();
        }

        public void TUpdate(Quote entity)
        {
            _quoteDal.Update(entity);
        }
    }
}