using Talabat.Models;

namespace Talabat.Dtos
{
    public class Orderdto
    {
        public int UserId { get; set; }
        public int Discount { get; set; }
        public int Total { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
    }
}
