using AspNetMvcMonolithic.Models.DomainModels.OrderAggregats;
using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;

namespace AspNetMvcMonolithic.Models.DomainModels.OrderHeaderAggregats
{
    public class Order
    {
        public Guid Id { get; set; }

        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; }

        public string OrderCode { get; set; }
        public DateTime OrderDate { get; set; }
        public string ShipName { get; set; }
        public string ShipAddress { get; set; }
        public string ShipCity { get; set; }
        public string ShipCountry { get; set; }
        public string ShipTel { get; set; }
        public bool IsDeleted { get; set; }

        public ICollection<OrderDetail> OrderDetailList { get; set; } = new List<OrderDetail>();
    }
}
