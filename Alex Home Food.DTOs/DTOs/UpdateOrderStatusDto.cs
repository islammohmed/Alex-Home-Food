using System.ComponentModel.DataAnnotations;

namespace Alex_Home_Food.DTOs
{
    public class UpdateOrderStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}