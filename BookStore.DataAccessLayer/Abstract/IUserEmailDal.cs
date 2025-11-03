using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookStore.EntityLayer.Concreate;

namespace BookStore.DataAccessLayer.Abstract
{
    public interface IUserEmailDal : IGenericDal<UserEmail>
    {
    }
}