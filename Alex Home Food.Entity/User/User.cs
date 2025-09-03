using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alex_Home_Food.Entity.User
{
    public class User
    {
        public int Id { get; set; }      
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public List<UserUserRole>? UserRoles { get; set; }
        public List<UserAddress>? Addresses { get; set; }
        public List<Order.Order>? Orders { get; set; }
    }
}
