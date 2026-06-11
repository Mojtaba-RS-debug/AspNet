using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;
using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;
using AspNetMvcMonolithic.Models.DomainModels.OrderHeaderAggregats;
using AspNetMvcMonolithic.Models.DomainModels.ProductAggregats;

namespace AspNetMvcMonolithic.Models.Services.Contracts
{
    public interface ICustomerRepository
    {
        Task<IResponse<Customer>> Insert(Customer customer);
        Task<IResponse<Customer>> Update(Customer customer);
        Task<IResponse<Customer>> Delete(Customer customer);
        Task<IResponse<IEnumerable<Customer>>> SelectAll();
    }
}
