using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.EntityLayer.Concreate
{
    public class UserEmail
    {
        public int UserEmailId { get; set; }
        public string Email { get; set; }
        public DateTime SubscribeDate { get; set; }
    }
}