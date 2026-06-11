

using AspNetMvcMonolithic.Models.DomainModels.OrderAggregats;

namespace AspNetMvcMonolithic.Models.DomainModels.ProductAggregats
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public byte Discount { get; set; }
        public string RecordDescription { get; set; }
        public bool IsDeleted { get; set; }

        public ICollection<OrderDetail> OrderDetails { get; set; }

       


    }
}
