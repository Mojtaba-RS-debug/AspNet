using AspNetMvcMonolithic.ApplicationService.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AspNetMvcMonolithic.ApplicationServices.Dtos.ProductDtos;

namespace AspNetMvcMonolithic.Controllers
{
    public class ProductsController : Controller
    {


        #region [- private Fileds -]
        private readonly IProductApplicationService _productApplicationService;
        #endregion

        #region [- ctor() -]
        public ProductsController(IProductApplicationService productApplicationService)
        {
            _productApplicationService = productApplicationService;

        }
        #endregion

        #region [- Index() -]
        public async Task<IActionResult> Index()
        {

            return View();
        }
        #endregion

        #region [- GetAll() -]
        public async Task<IActionResult> GetAll()
        {
            Guard_ProductService();
            var getAllRespons = await _productApplicationService.GetAll();
            var respons = getAllRespons.Value.GetProductDtosList;
            return Json(respons);
        } 
        #endregion

        #region [- Guard_ProductService() -]
        public ObjectResult Guard_ProductService()
        {
            if (_productApplicationService == null)
            {
                return Problem($"{nameof(_productApplicationService)} is null");
            }
            return null;
        } 
        #endregion


    }
}
