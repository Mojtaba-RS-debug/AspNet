using AspNetMvcMonolithic.Frameworks;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks;
using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;
using AspNetMvcMonolithic.Models.DomainModels.ProductAggregats;
using AspNetMvcMonolithic.Models.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using System.Net;
namespace AspNetMvcMonolithic.Models.Services.Repositories
{
    public class ProductRepository : IProductRepository
    {
        #region [- private Fileds -]
        private readonly ProjectDbContext _context;
        #endregion

        #region [- ctor() -]
        public ProductRepository(ProjectDbContext context)
        {
            _context = context;
        }

        #endregion

        #region [- SelectAll() -]
        public async Task<IResponse<IEnumerable<Product>>> SelectAll()
        {
            try
            {
                var product = await _context.Set<Product>().AsNoTracking().ToListAsync();
                return product is null ?
                     new Response<IEnumerable<Product>>(false, HttpStatusCode.UnprocessableContent, ResponseMessage.NullInput, null) :
                     new Response<IEnumerable<Product>>(true, HttpStatusCode.OK, ResponseMessage.SuccessfullOperation, product);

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
