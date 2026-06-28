using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;
using AspNetMvcMonolithic.Models.DomainModels.OrderAggregats;

namespace AspNetMvcMonolithic.ApplicationServices.Dtos.OrderDtos
{
    public class PostOrderDto
    {
        public Guid CustomerId { get; set; }
        public string Seller { get; set; }
        public string Buyer { get; set; }

        public List<PostOrderDetailDto> PostOrderDetailDtos { get; set; } = new List<PostOrderDetailDto>();
    }
}
