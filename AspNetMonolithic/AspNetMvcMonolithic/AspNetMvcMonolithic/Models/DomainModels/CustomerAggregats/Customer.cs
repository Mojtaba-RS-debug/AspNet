using AspNetMvcMonolithic.Models.Frameworks;

namespace AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats
{
    public class Customer :  IDbSetEntity

    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Phone { get; set; }
        public bool IsDeleted { get; set; }

    }
}
