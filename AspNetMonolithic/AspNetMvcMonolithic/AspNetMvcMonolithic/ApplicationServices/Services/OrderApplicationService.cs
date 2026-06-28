using AspNetMvcMonolithic.ApplicationServices.Dtos.CustomerDtos;
using AspNetMvcMonolithic.ApplicationServices.Dtos.OrderDtos;
using AspNetMvcMonolithic.ApplicationServices.Services.Contracts;
using AspNetMvcMonolithic.Frameworks;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;
using AspNetMvcMonolithic.Models.DomainModels.OrderAggregats;
using AspNetMvcMonolithic.Models.DomainModels.OrderHeaderAggregats;
using AspNetMvcMonolithic.Models.Services.Contracts;
using AspNetMvcMonolithic.Models.Services.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace AspNetMvcMonolithic.ApplicationServices.Services
{
    public class OrderApplicationService : IOrderApplicationService
    {
        #region [ private readonly ]
        private readonly IOrderRepository _orderRepository;
        #endregion

        #region [ ctor() ]
        public OrderApplicationService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }


        #endregion

        #region [- Post() -]
        public async Task<IResponse<PostOrderDto>> Post(PostOrderDto postOrderDto)
        {
            if (postOrderDto == null)
            {
                return new Response<PostOrderDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
            }

            var order = new OrderHeader()
            {
                CustomerId = postOrderDto.CustomerId,
                Seller = postOrderDto.Seller,
                Buyer = postOrderDto.Buyer,

                OrderDetails = postOrderDto.PostOrderDetailDtos.Select(od => new OrderDetail
                {
                    ProductId = od.ProductId,
                    UnitPrice = od.UnitPrice,
                    Quantity = od.Quantity,
                    Discount = od.Discount
                }).ToList()
            };

            var insert = await _orderRepository.Insert(order);
            if (!insert.IsSuccessfull)
            {
                return new Response<PostOrderDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.Error, null);
            }
            var respons = new Response<PostOrderDto>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, postOrderDto);
            return respons;
        }
        #endregion

        #region [- Put() -]
        public async Task<IResponse<PutOrderDto>> Put(PutOrderDto putOrderDto)
        {
            if (putOrderDto == null)
            {
                return new Response<PutOrderDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
            }

            var order = new OrderHeader()
            {
                Id = putOrderDto.Id,
                CustomerId = putOrderDto.CustomerId,
                Seller = putOrderDto.Seller,
                Buyer = putOrderDto.Buyer,

                OrderDetails = putOrderDto.PutOrderDetailDtos.Select(od => new OrderDetail
                {
                    ProductId = od.ProductId,
                    UnitPrice = od.UnitPrice,
                    Quantity = od.Quantity,
                    Discount = od.Discount
                }).ToList()
            };


            var update = await _orderRepository.Update(order);
            if (!update.IsSuccessfull)
            {
                return new Response<PutOrderDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.Error, null);
            }
            var respons = new Response<PutOrderDto>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, putOrderDto);
            return respons;
        }
        #endregion

        #region [- Delete() -]
        public async Task<IResponse<DeleteOrderDto>> Delete(DeleteOrderDto deleteOrderDto)
        {
            if (deleteOrderDto == null)
            {
                return new Response<DeleteOrderDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
            }

            var order = new OrderHeader()
            {
                Id = deleteOrderDto.Id
            };

            var Delete = await _orderRepository.Delete(order);
            if (!Delete.IsSuccessfull)
            {
                return new Response<DeleteOrderDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.Error, null);
            }
            var respons = new Response<DeleteOrderDto>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, deleteOrderDto);
            return respons;
        }
        #endregion

        #region [- GetByCustomerId() -]
        public async Task<IResponse<GetAllOrderDto>> GetByCustomerId(PostCustomerId postCustomerId)
        {

                var customerID = new OrderHeader()
                {
                    CustomerId = postCustomerId.CustomerId
                };

                var order = await _orderRepository.SelectByCustomerId(customerID);

                if (order is null)
                {
                    return new Response<GetAllOrderDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
                }
                if (!order.IsSuccessfull)
                {
                    return new Response<GetAllOrderDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.Error, null);
                }

                var Orders = new GetAllOrderDto() { GetOrderDtos = new List<GetOrderDto>() };
                foreach (var item in order.Value)
                {
                    var GetById = new GetOrderDto()
                    {
                        Id = item.Id,
                        CustomerId = item.CustomerId,
                        Seller = item.Seller,
                        Buyer = item.Buyer,

                        GetOrderDetailDtos = item.OrderDetails.Select(od => new GetOrderDetailDto
                        {
                            Id = od.Id,
                            OrderId = od.OrderHeaderId,
                            ProductId = od.ProductId,
                            Title = od.Product?.Title ?? "Indefinite",
                            UnitPrice = od.UnitPrice,
                            Quantity = od.Quantity,
                            Discount = od.Discount

                        }).ToList()


                    };

                    Orders.GetOrderDtos.Add(GetById);

                }
                var respons = new Response<GetAllOrderDto>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, Orders);
                return respons;
            
        } 
        #endregion
    }
}

