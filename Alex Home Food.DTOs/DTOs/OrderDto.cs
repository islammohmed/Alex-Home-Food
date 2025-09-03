using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alex_Home_Food.Business.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public List<OrderItemDto>? Items { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string DeliveryAddress { get; set; } = string.Empty;
        public decimal TotalPrice => Items?.Sum(item => item.TotalPrice) ?? 0;
    }
}
