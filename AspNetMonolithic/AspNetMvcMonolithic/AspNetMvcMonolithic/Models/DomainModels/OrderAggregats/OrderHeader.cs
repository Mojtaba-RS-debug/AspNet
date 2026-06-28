using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;
using AspNetMvcMonolithic.Models.DomainModels.OrderAggregats;
using AspNetMvcMonolithic.Models.Frameworks;
using System;

namespace AspNetMvcMonolithic.Models.DomainModels.OrderHeaderAggregats
{
    public class OrderHeader : IDbSetEntity
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; }
        public string Seller { get; set; }
        public string Buyer { get; set; }
        public bool IsDeleted { get; set; }

        public ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
