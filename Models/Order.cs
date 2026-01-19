namespace Talabat.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int Discount { get; set; }
        public int Total { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public Status Status { get; set; } = Status.Pending;
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
    public enum Status
    {
        Pending,
        Completed,
        Cancelled
    }
}
