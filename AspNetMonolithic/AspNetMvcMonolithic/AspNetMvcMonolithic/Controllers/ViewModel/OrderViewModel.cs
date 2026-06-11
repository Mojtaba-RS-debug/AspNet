namespace AspNetMvcMonolithic.Controllers.ViewModel
{
    public class OrderViewModel
    {
        public List<OrderDetailViewModel> OrderDetailViewModel { get; set; }

        public decimal TotalPrice
        {
            get
            {
                return OrderDetailViewModel.Sum(x => x.Total);
            }
        }
    }
}
