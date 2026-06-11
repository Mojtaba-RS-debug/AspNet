using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;
using AspNetMvcMonolithic.Models.DomainModels.OrderAggregats;

namespace AspNetMvcMonolithic.ApplicationServices.Dtos.OrderDtos
{
    public class PostOrderDto
    {
        public Guid CustomerId { get; set; }
        public string OrderCode { get; set; }
        public string ShipName { get; set; }
        public string ShipAddress { get; set; }
        public string ShipCity { get; set; }
        public string ShipCountry { get; set; }
        public string ShipTel { get; set; }

        public List<PostOrderDetailDto> OrderDetaillist { get; set; } = new List<PostOrderDetailDto>();
    }
}
