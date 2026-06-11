using AspNetMvcMonolithic.ApplicationServices.Dtos.CustomerDtos;

namespace AspNetMvcMonolithic.ApplicationServices.Dtos.OrderDtos
{
    public class GetAllOrderDto
    {
        public List<GetOrderDto> GetAllOrderDtosList { get; set; }
    }
}
