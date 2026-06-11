using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;
using AspNetMvcMonolithic.Models.DomainModels.ProductAggregats;

namespace AspNetMvcMonolithic.Models.Services.Contracts
{
    public interface IProductRepository 
    {
        Task<IResponse<IEnumerable<Product>>> SelectAll();
    }
}
