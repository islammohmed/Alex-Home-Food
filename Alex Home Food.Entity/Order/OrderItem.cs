using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alex_Home_Food.Entity.Order
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int FoodId { get; set; }
        public Food.Food? Food { get; set; } 
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
