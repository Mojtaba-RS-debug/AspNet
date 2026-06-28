using AspNetMvcMonolithic.Models.DomainModels.OrderHeaderAggregats;
using AspNetMvcMonolithic.Models.DomainModels.ProductAggregats;
using AspNetMvcMonolithic.Models.Frameworks;
using System.Data.SqlTypes;

namespace AspNetMvcMonolithic.Models.DomainModels.OrderAggregats
{
    public class OrderDetail : IDbSetEntity
    {
        public Guid Id { get; set; }

        public Guid OrderHeaderId { get; set; }
        public OrderHeader OrderHeader { get; set; }

        public Guid ProductId { get; set; }
        public Product Product { get; set; } 

        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public byte Discount { get; set; }
    }
}
