namespace AspNetMvcMonolithic.ApplicationServices.Dtos.OrderDtos
{
    public class GetOrderDto
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string OrderCode { get; set; }
        public DateTime OrderDate { get; set; }
        public string ShipName { get; set; }
        public string ShipAddress { get; set; }
        public string ShipCity { get; set; }
        public string ShipCountry { get; set; }
        public string ShipTel { get; set; }

        public List<GetOrderDetailDto> OrderDetaillist { get; set; } = new List<GetOrderDetailDto>();
    }
}
