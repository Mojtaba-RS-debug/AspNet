using AspNetMvcMonolithic.Frameworks;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;
using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;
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
        public async Task<IResponse<Order>> Delete(Order order)
        {
            try
            {
                if (order == null)
                {
                    return new Response<Order>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
                }

                var jsonParam = new SqlParameter("@Id", System.Data.SqlDbType.UniqueIdentifier)
                {
                    Value = order.Id
                };

                await _context.Database.ExecuteSqlRawAsync("EXEC dbo.usp_DeleteOrder @Id", jsonParam);

                var respons = new Response<Order>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, order);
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
        public async Task<IResponse<Order>> Insert(Order order)
        {
            try
            {
                if (order == null)
                {
                    return new Response<Order>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
                }

                var serialize = new
                {
                    Order = new
                    {
                        order.CustomerId,
                        order.OrderCode,
                        order.ShipName,
                        order.ShipAddress,
                        order.ShipCity,
                        order.ShipCountry,
                        order.ShipTel,
                    },
                    OrderDetail = order.OrderDetailList.Select(d => new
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

                var respons = new Response<Order>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, order);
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
        public async Task<IResponse<Order>> Update(Order order)
        {
            try
            {
                if (order == null)
                {
                    return new Response<Order>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
                }

                var serialize = new
                {
                    Order = new
                    {
                        order.Id,
                        order.CustomerId,
                        order.OrderCode,
                        order.ShipName,
                        order.ShipAddress,
                        order.ShipCity,
                        order.ShipCountry,
                        order.ShipTel,
                    },
                    OrderDetail = order.OrderDetailList.Select(d => new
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

                var respons = new Response<Order>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, order);
                return respons;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
        #endregion

        #region [- SelectById() -]
        public async Task<IResponse<IEnumerable<Order>>> SelectById(Guid id)
        {
            var orders = await _context.Orders
            .Include(o => o.OrderDetailList) // واکشی جزئیات هر سفارش
            .ThenInclude(od => od.Product) // اگر می‌خواهید نام محصول را هم داشته باشید
            .Where(o => o.CustomerId == id)
            .OrderByDescending(o => o.OrderDate) // جدیدترین‌ها اول باشند
            .AsNoTracking()
            .ToListAsync();

            return orders is null ?
                     new Response<IEnumerable<Order>>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null) :
                     new Response<IEnumerable<Order>>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, orders);
        } 
        #endregion
    }
}
