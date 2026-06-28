using AspNetMvcMonolithic.ApplicationServices.Dtos.CustomerDtos;
using AspNetMvcMonolithic.ApplicationServices.Dtos.OrderDtos;
using AspNetMvcMonolithic.ApplicationServices.Dtos.ProductDtos;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;

namespace AspNetMvcMonolithic.ApplicationServices.Services.Contracts
{
    public interface IOrderApplicationService 
    {
        Task<IResponse<PostOrderDto>> Post(PostOrderDto postOrderDto);
        Task<IResponse<PutOrderDto>> Put(PutOrderDto putOrderDto);
        Task<IResponse<DeleteOrderDto>> Delete(DeleteOrderDto deleteOrderDto);
        Task<IResponse<GetAllOrderDto>> GetByCustomerId(PostCustomerId PostCustomerId);
    }
}
