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
    public class UserEmailManager : IUserEmailService
    {
        private readonly IUserEmailDal _userEmailDal;

        public UserEmailManager(IUserEmailDal userEmailDal)
        {
            _userEmailDal = userEmailDal;
        }

        public void TAdd(UserEmail entity)
        {
            entity.SubscribeDate = DateTime.Now;
            _userEmailDal.Add(entity);
        }

        public void TDelete(int ID)
        {
            _userEmailDal.Delete(ID);
        }

        public List<UserEmail> TGetAll()
        {
            return _userEmailDal.GetAll();
        }

        public UserEmail TGetById(int ID)
        {
            return _userEmailDal.GetById(ID);
        }

        public void TUpdate(UserEmail entity)
        {
            _userEmailDal.Update(entity);
        }
    }
}