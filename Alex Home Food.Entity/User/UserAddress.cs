using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alex_Home_Food.Entity.User
{
    public class UserAddress
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? AddressLine { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public bool IsPrimary { get; set; }
    }
}
