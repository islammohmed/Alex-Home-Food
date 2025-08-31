using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alex_Home_Food.Entity.Order
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User.User? User { get; set; }

        public List<OrderItem>? Items { get; set; }

        public OrderStatus Status { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;

        public string DeliveryAddress { get; set; } = string.Empty; // snapshot of address at order time
    }

}
