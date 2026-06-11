using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;
using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;
using AspNetMvcMonolithic.Models.DomainModels.OrderHeaderAggregats;

namespace AspNetMvcMonolithic.Models.Services.Contracts
{
    public interface IOrderRepository
    {
        Task<IResponse<Order>> Insert(Order order);
        Task<IResponse<Order>> Update(Order order);
        Task<IResponse<Order>> Delete(Order order);
        Task<IResponse<IEnumerable<Order>>> SelectById(Guid id);
    }
}
