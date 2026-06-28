using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;

namespace AspNetMvcMonolithic.ApplicationServices.Dtos.OrderDtos
{
    public class PutOrderDto
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string Seller { get; set; }
        public string Buyer { get; set; }

        public List<PutOrderDetailDto> PutOrderDetailDtos { get; set; } = new List<PutOrderDetailDto>();
    }
}
