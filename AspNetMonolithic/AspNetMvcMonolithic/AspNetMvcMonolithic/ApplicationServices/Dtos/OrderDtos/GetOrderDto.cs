namespace AspNetMvcMonolithic.ApplicationServices.Dtos.OrderDtos
{
    public class GetOrderDto
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string Seller { get; set; }
        public string Buyer { get; set; }

        public List<GetOrderDetailDto> GetOrderDetailDtos { get; set; } = new List<GetOrderDetailDto>();
    }
}
