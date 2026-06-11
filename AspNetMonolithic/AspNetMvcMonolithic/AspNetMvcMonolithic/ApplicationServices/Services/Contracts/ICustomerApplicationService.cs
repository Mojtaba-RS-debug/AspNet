using AspNetMvcMonolithic.ApplicationServices.Dtos.CustomerDtos;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;

namespace AspNetMvcMonolithic.ApplicationServices.Services.Contracts
{
    public interface ICustomerApplicationService
    {
        Task<IResponse<GetAllCustomerDtoList>> GetAll();
        Task<IResponse<PostCustomerDto>> Post(PostCustomerDto postCustomerDto);
        Task<IResponse<PutCustomerDto>> Put(PutCustomerDto putCustomerDto);
        Task<IResponse<DeleteCustomerDto>> Delete(DeleteCustomerDto deleteCustomerDto);
    }
}
