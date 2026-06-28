using AspNetMvcMonolithic.Frameworks;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;
using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;
using AspNetMvcMonolithic.Models.DomainModels.OrderHeaderAggregats;
using AspNetMvcMonolithic.Models.DomainModels.ProductAggregats;
using AspNetMvcMonolithic.Models.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace AspNetMvcMonolithic.Models.Services.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        #region [- private Fileds -]
        private readonly ProjectDbContext _context;
        #endregion

        #region [- ctor() -]
        public CustomerRepository(ProjectDbContext context)
        {
            _context = context;
        }
        #endregion

        #region [- Delete() -]
        public async Task<IResponse<Customer>> Delete(Customer customer)
        {
            try
            {
                var delete = _context.Set<Customer>().FirstOrDefault(p => p.Id == customer.Id);
                if (delete == null)
                {
                    return new Response<Customer>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
                }

                delete.IsDeleted=true;
                await _context.SaveChangesAsync();
                var respons = new Response<Customer>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, customer);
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
        public async Task<IResponse<Customer>> Insert(Customer customer)
        {
            try
            {
                if (customer == null)
                {
                    return new Response<Customer>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
                }

                await _context.Set<Customer>().AddAsync(customer);
                await _context.SaveChangesAsync();
                var respons = new Response<Customer>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, customer);
                return respons;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        } 
        #endregion

        #region [- SelectAll() -]
        public async Task<IResponse<IEnumerable<Customer>>> SelectAll()
        {
            
            try
            {
                
                var customer = await _context.Set<Customer>().AsNoTracking().ToListAsync();
                return customer is null ?
                     new Response<IEnumerable<Customer>>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null) :
                     new Response<IEnumerable<Customer>>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, customer);

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
        #endregion

        #region [- Update() -]
        public async Task<IResponse<Customer>> Update(Customer customer)
        {
            try
            {
                if (customer is null)
                {
                    return new Response<Customer>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null);
                }
                _context.Set<Customer>().Update(customer);
                await _context.SaveChangesAsync();
                var respons = new Response<Customer>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, customer);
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
