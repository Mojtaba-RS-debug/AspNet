namespace AspNetMvcMonolithic.Controllers.ViewModel
{
    public class OrderDetailViewModel
    {
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public byte Discount { get; set; }

        public decimal Total
        {
            get
            {
                var total = UnitPrice * Quantity;
                var discountAmount = (total * Discount)/100;
                total = total - discountAmount;
                return total;
            }
        }
    }
}
