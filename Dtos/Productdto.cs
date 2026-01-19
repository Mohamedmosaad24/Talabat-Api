using Talabat.Models;

namespace Talabat.Dtos
{
    public class Productdto
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public int Quantity { get; set; }
        public string Image { get; set; }
        public int CategoryId { get; set; }
    }
}
