using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;
using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;
using AspNetMvcMonolithic.Models.DomainModels.OrderHeaderAggregats;

namespace AspNetMvcMonolithic.Models.Services.Contracts
{
    public interface IOrderRepository
    {
        Task<IResponse<OrderHeader>> Insert(OrderHeader orderHeader);
        Task<IResponse<OrderHeader>> Update(OrderHeader orderHeader);
        Task<IResponse<OrderHeader>> Delete(OrderHeader orderHeader);
        Task<IResponse<IEnumerable<OrderHeader>>> SelectByCustomerId(OrderHeader orderHeader);
    }
}
