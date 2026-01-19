using Talabat.Models;

namespace Talabat.Dtos
{
    public class Orderitemdto
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int Price { get; set; }
    }
}
