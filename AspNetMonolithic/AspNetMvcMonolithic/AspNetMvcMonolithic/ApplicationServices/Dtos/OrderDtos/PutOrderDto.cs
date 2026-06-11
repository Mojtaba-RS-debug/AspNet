using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;

namespace AspNetMvcMonolithic.ApplicationServices.Dtos.OrderDtos
{
    public class PutOrderDto
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string OrderCode { get; set; }
        public string ShipName { get; set; }
        public string ShipAddress { get; set; }
        public string ShipCity { get; set; }
        public string ShipCountry { get; set; }
        public string ShipTel { get; set; }

        public List<PutOrderDetailDto> OrderDetaillist { get; set; } = new List<PutOrderDetailDto>();
    }
}
