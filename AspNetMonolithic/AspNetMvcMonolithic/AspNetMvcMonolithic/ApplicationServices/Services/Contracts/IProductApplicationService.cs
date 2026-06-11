using AspNetMvcMonolithic.ApplicationServices.Dtos.ProductDtos;
using AspNetMvcMonolithic.ApplicationServices.Services.Contracts;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;

namespace AspNetMvcMonolithic.ApplicationService.Services.Contracts
{
    public interface IProductApplicationService 
    {
        Task<IResponse<GetAllProductDtoList>> GetAll();
    }
}
