using AspNetMvcMonolithic.ApplicationServices.Dtos.CustomerDtos;
using AspNetMvcMonolithic.ApplicationServices.Dtos.ProductDtos;
using AspNetMvcMonolithic.ApplicationServices.Services.Contracts;
using AspNetMvcMonolithic.Frameworks;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;
using AspNetMvcMonolithic.Models;
using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;
using AspNetMvcMonolithic.Models.DomainModels.ProductAggregats;
using AspNetMvcMonolithic.Models.Services.Contracts;
using AspNetMvcMonolithic.Models.Services.Repositories;
using System.Net;

namespace AspNetMvcMonolithic.ApplicationServices.Services
{
    public class CustomerApplicationService : ICustomerApplicationService
    {
        #region [- private Fileds -]
        private readonly ICustomerRepository _customerRepository;
        #endregion

        #region [- ctor() -]
        public CustomerApplicationService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        #endregion

        #region [- Post() -]
        public async Task<IResponse<PostCustomerDto>> Post(PostCustomerDto postCustomerDto)
        {
            if (postCustomerDto == null)
            {
                return new Response<PostCustomerDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
            }
            var customer = new Customer()
            {
                FirstName = postCustomerDto.FirstName,
                LastName = postCustomerDto.LastName,
                NationalCode = postCustomerDto.NationalCode,
                Address = postCustomerDto.Address,
                City = postCustomerDto.City,
                Country = postCustomerDto.Country,
                Phone = postCustomerDto.Phone
            };

            var insert = await _customerRepository.Insert(customer);
            if (!insert.IsSuccessfull)
            {
                return new Response<PostCustomerDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.Error, null);
            }
            var respons = new Response<PostCustomerDto>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, postCustomerDto);
            return respons;
        }
        #endregion

        #region [- Put() -]
        public async Task<IResponse<PutCustomerDto>> Put(PutCustomerDto putCustomerDto)
        {
            if (putCustomerDto == null)
            {
                return new Response<PutCustomerDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
            }
            var customer = new Customer()
            {
                Id = putCustomerDto.Id,
                FirstName = putCustomerDto.FirstName,
                LastName = putCustomerDto.LastName,
                NationalCode = putCustomerDto.NationalCode,
                Address = putCustomerDto.Address,
                City = putCustomerDto.City,
                Country = putCustomerDto.Country,
                Phone = putCustomerDto.Phone
            };
            var update = await _customerRepository.Update(customer);
            if (!update.IsSuccessfull)
            {
                return new Response<PutCustomerDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.Error, null);
            }
            var respons = new Response<PutCustomerDto>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, putCustomerDto);
            return respons;
        } 
        #endregion

        #region [- Delete() -]
        public async Task<IResponse<DeleteCustomerDto>> Delete(DeleteCustomerDto deleteCustomerDto)
        {
            if (deleteCustomerDto is null)
            {
                return new Response<DeleteCustomerDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
            }
            var customer = new Customer()
            {
                Id = deleteCustomerDto.Id
            };
            var delete = await _customerRepository.Delete(customer);
            if (!delete.IsSuccessfull)
            {
                return new Response<DeleteCustomerDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.Error, null);
            }
            var respons = new Response<DeleteCustomerDto>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, deleteCustomerDto);
            return respons;
        }
        #endregion

        #region [- GetAll() -]
        public async Task<IResponse<GetAllCustomerDtoList>> GetAll()
        {
            var customer = await _customerRepository.SelectAll();
            if (customer is null)
            {
                return new Response<GetAllCustomerDtoList>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
            }
            if (!customer.IsSuccessfull)
            {
                return new Response<GetAllCustomerDtoList>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.Error, null);
            }
            var customers = new GetAllCustomerDtoList() { GetAllCustomerDtosList = new List<GetCustomerDto>() };
            foreach (var item in customer.Value)
            {
                var p = new GetCustomerDto()
                {
                    Id = item.Id,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    NationalCode = item.NationalCode,
                    Address = item.Address,
                    City = item.City,
                    Country = item.Country,
                    Phone = item.Phone
                };
                customers.GetAllCustomerDtosList.Add(p);
            }
            var respons = new Response<GetAllCustomerDtoList>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, customers);
            return respons;
        } 
        #endregion


    }
}
