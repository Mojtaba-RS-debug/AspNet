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

            var order = new Order()
            {
                CustomerId = postOrderDto.CustomerId,
                OrderCode = postOrderDto.OrderCode,
                ShipName = postOrderDto.ShipName,
                ShipAddress = postOrderDto.ShipAddress,
                ShipCity = postOrderDto.ShipCity,
                ShipCountry = postOrderDto.ShipCountry,
                ShipTel = postOrderDto.ShipTel,

                OrderDetailList = postOrderDto.OrderDetaillist.Select(od => new OrderDetail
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

            var order = new Order()
            {
                Id = putOrderDto.Id,
                CustomerId = putOrderDto.CustomerId,
                OrderCode = putOrderDto.OrderCode,
                ShipName = putOrderDto.ShipName,
                ShipAddress = putOrderDto.ShipAddress,
                ShipCity = putOrderDto.ShipCity,
                ShipCountry = putOrderDto.ShipCountry,
                ShipTel = putOrderDto.ShipTel,

                OrderDetailList = putOrderDto.OrderDetaillist.Select(od => new OrderDetail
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

            var order = new Order()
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

        #region [- SelectById() -]
        public async Task<IResponse<GetAllOrderDto>> SelectById(Guid id)
        {
            try
            {
                var order = await _orderRepository.SelectById(id);

                if (order is null)
                {
                    return new Response<GetAllOrderDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
                }
                if (!order.IsSuccessfull)
                {
                    return new Response<GetAllOrderDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.Error, null);
                }

                var Orders = new GetAllOrderDto() { GetAllOrderDtosList = new List<GetOrderDto>() };
                foreach (var item in order.Value)
                {
                    var GetById = new GetOrderDto()
                    {
                        Id = item.Id,
                        CustomerId = item.CustomerId,
                        OrderCode = item.OrderCode,
                        OrderDate = item.OrderDate,
                        ShipName = item.ShipName,
                        ShipAddress = item.ShipAddress,
                        ShipCity = item.ShipCity,
                        ShipCountry = item.ShipCountry,
                        ShipTel = item.ShipTel,

                        OrderDetaillist = item.OrderDetailList.Select(od => new GetOrderDetailDto
                        {
                            Id = od.Id,
                            OrderId = od.OrderId,
                            ProductId = od.ProductId,
                            Title = od.Product?.Title ?? "Indefinite",
                            UnitPrice = od.UnitPrice,
                            Quantity = od.Quantity,
                            Discount = od.Discount

                        }).ToList()


                    };

                    Orders.GetAllOrderDtosList.Add(GetById);

                }
                var respons = new Response<GetAllOrderDto>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, Orders);
                return respons;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            
        } 
        #endregion
    }
}

