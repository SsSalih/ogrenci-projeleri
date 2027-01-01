using Microsoft.EntityFrameworkCore;

namespace MasaLand.Data
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime DateTime { get; set; }
        public string FullName { get; set; } = null!;
        public string Description { get; set; }
        public string City { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? PostalCode { get; set; }
        public string Telephone { get; set; } = null!;
        public int TotalPrice { get; set; }
        public string? OrderNote { get; set; }

    }

    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int ProductId { get; set; }
        public Product Product{ get; set; }
        public string? ProductImageUrl { get; set; }
        public int Quantity { get; set; }
        public int Price { get; set; }

        
    }
}
