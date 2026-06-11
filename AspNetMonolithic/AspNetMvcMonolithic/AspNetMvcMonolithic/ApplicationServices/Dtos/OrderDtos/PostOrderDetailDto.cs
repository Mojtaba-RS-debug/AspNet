namespace AspNetMvcMonolithic.ApplicationServices.Dtos.OrderDtos
{
    public class PostOrderDetailDto
    {
        public Guid ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public byte Discount { get; set; }
    }
}
