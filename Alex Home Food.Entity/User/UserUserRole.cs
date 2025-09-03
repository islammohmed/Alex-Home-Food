using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alex_Home_Food.Entity.User
{
    public class UserUserRole
    {
        public int UserId { get; set; }
        public User? User { get; set; }
        public int UserRoleId { get; set; }
        public UserRole? UserRole { get; set; }
    }
}
