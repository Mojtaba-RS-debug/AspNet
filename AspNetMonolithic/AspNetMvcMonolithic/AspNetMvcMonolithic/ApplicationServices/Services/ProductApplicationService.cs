using AspNetMvcMonolithic.ApplicationService.Services.Contracts;
using AspNetMvcMonolithic.ApplicationServices.Dtos.ProductDtos;
using AspNetMvcMonolithic.Frameworks;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;
using AspNetMvcMonolithic.Models.DomainModels.ProductAggregats;
using AspNetMvcMonolithic.Models.Services.Contracts;
using System.Net;


namespace AspNetMvcMonolithic.ApplicationServices.Services
{
    public class ProductApplicationService : IProductApplicationService
    {
        #region [- private Fileds -]
        private readonly IProductRepository _productRepository;
        #endregion

        #region [- ctor() -]
        public ProductApplicationService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        #endregion

        #region [- GetAll() -]
        public async Task<IResponse<GetAllProductDtoList>> GetAll()
        {
            var product = await _productRepository.SelectAll();
            if (product is null)
            {
                return new Response<GetAllProductDtoList>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
            }
            if (!product.IsSuccessfull)
            {
                return new Response<GetAllProductDtoList>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.Error, null);
            }
            var products = new GetAllProductDtoList() { GetProductDtosList = new List<GetProductDto>() };
            foreach (var item in product.Value)
            {
                var p = new GetProductDto()
                {
                    Id = item.Id,
                    Code = item.Code,
                    Title = item.Title,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    Discount = item.Discount,
                    RecordDescription = item.RecordDescription
                };
                products.GetProductDtosList.Add(p);
            }
            var respons = new Response<GetAllProductDtoList>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, products);
            return respons;

        }
        #endregion


    }

       








        
    



}
