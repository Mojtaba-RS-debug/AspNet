using AspNetMvcMonolithic.ApplicationServices.Dtos.OrderDtos;
using AspNetMvcMonolithic.Frameworks;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;
using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;
using AspNetMvcMonolithic.Models.DomainModels.OrderAggregats;
using AspNetMvcMonolithic.Models.DomainModels.OrderHeaderAggregats;
using AspNetMvcMonolithic.Models.DomainModels.ProductAggregats;
using AspNetMvcMonolithic.Models.Services.Contracts;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace AspNetMvcMonolithic.Models.Services.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        #region [ private readonly ]
        private readonly ProjectDbContext _context;
        #endregion

        #region [- ctor() -]
        public OrderRepository(ProjectDbContext context)
        {
            _context = context;
        }
        #endregion

        #region [- Delete() -]
        public async Task<IResponse<OrderHeader>> Delete(OrderHeader orderHeader)
        {
            try
            {
                if (orderHeader == null)
                {
                    return new Response<OrderHeader>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
                }

                var jsonParam = new SqlParameter("@Id", System.Data.SqlDbType.UniqueIdentifier)
                {
                    Value = orderHeader.Id
                };

                await _context.Database.ExecuteSqlRawAsync("EXEC dbo.usp_DeleteOrder @Id", jsonParam);

                var respons = new Response<OrderHeader>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, orderHeader);
                return respons;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        } 
        #endregion

        #region [- Insert() -]
        public async Task<IResponse<OrderHeader>> Insert(OrderHeader orderHeader)
        {
            try
            {
                if (orderHeader == null)
                {
                    return new Response<OrderHeader>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
                }

                var serialize = new
                {
                    OrderHeader = new
                    {
                        orderHeader.CustomerId,
                        orderHeader.Seller,
                        orderHeader.Buyer
                    },
                    OrderDetail = orderHeader.OrderDetails.Select(d => new
                    {
                        ProductID = d.ProductId,
                        d.UnitPrice,
                        d.Quantity,
                        d.Discount
                    }).ToList()
                };

                string jsonString = JsonSerializer.Serialize(serialize);


                var jsonParam = new SqlParameter("@OrderJson", System.Data.SqlDbType.NVarChar)
                {
                    Value = jsonString
                };

                await _context.Database.ExecuteSqlRawAsync("EXEC dbo.usp_SaveOrder @OrderJson", jsonParam);

                var respons = new Response<OrderHeader>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, orderHeader);
                return respons;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }


        }
        #endregion

        #region [- Update() -]
        public async Task<IResponse<OrderHeader>> Update(OrderHeader orderHeader)
        {
            try
            {
                if (orderHeader == null)
                {
                    return new Response<OrderHeader>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
                }

                var serialize = new
                {
                    OrderHeader = new
                    {
                        orderHeader.Id,
                        orderHeader.CustomerId,
                        orderHeader.Seller,
                        orderHeader.Buyer
                    },
                    OrderDetail = orderHeader.OrderDetails.Select(d => new
                    {
                        ProductID = d.ProductId,
                        d.UnitPrice,
                        d.Quantity,
                        d.Discount
                    }).ToList()
                };

                string jsonString = JsonSerializer.Serialize(serialize);


                var jsonParam = new SqlParameter("@OrderJson", System.Data.SqlDbType.NVarChar)
                {
                    Value = jsonString
                };

                await _context.Database.ExecuteSqlRawAsync("EXEC dbo.usp_UpdateOrder @OrderJson", jsonParam);

                var respons = new Response<OrderHeader>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, orderHeader);
                return respons;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
        #endregion

        #region [- SelectByCustomerId() -]
        public async Task<IResponse<IEnumerable<OrderHeader>>> SelectByCustomerId(OrderHeader orderHeader)
        {
            try
            {
                var orders = await _context.Set<OrderHeader>()
                .AsNoTracking()
                .Include(o => o.OrderDetails) 
                .ThenInclude(od => od.Product) 
                .Where(o => o.CustomerId == orderHeader.CustomerId)
                .ToListAsync();

                return orders is null ?
                         new Response<IEnumerable<OrderHeader>>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null) :
                         new Response<IEnumerable<OrderHeader>>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, orders);
            }
            catch (Exception)
            {

                throw;
            }
            
        } 
        #endregion
    }
}
