using Talabat.Models;

namespace Talabat.Dtos
{
    public class Cartdto
    {
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int Price { get; set; }
    }
}
