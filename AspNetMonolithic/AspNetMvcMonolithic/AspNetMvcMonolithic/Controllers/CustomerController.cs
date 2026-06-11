using AspNetMvcMonolithic.ApplicationService.Services.Contracts;
using AspNetMvcMonolithic.ApplicationServices.Dtos.CustomerDtos;
using AspNetMvcMonolithic.ApplicationServices.Services;
using AspNetMvcMonolithic.ApplicationServices.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetMvcMonolithic.Controllers
{
    public class CustomerController : Controller
    {
        #region [- private Fileds -]
        private readonly ICustomerApplicationService _customerApplicationService;
        #endregion

        #region [- ctor() -]
        public CustomerController(ICustomerApplicationService customerApplicationService)
        {
            _customerApplicationService = customerApplicationService;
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
            var getAllRespons = await _customerApplicationService.GetAll();
            var respons = getAllRespons.Value.GetAllCustomerDtosList;
            return Json(respons);
        }
        #endregion

        #region [- Post() -]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody]PostCustomerDto postCustomerDto)
        {
            Guard_ProductService();
            if (ModelState.IsValid)
            {
                var customer = await _customerApplicationService.Post(postCustomerDto);
                return customer.IsSuccessfull ? Ok() : BadRequest();
            }
            else
            {
                return BadRequest();
            }

        }
        #endregion

        #region [- Put() -]
        [HttpPost]
        public async Task<IActionResult> Put([FromBody] PutCustomerDto putCustomerDto)
        {
            Guard_ProductService();

            if (ModelState.IsValid)
            {
                try
                {
                    var product = await _customerApplicationService.Put(putCustomerDto);
                    return product.IsSuccessfull ? Ok() : BadRequest();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(putCustomerDto.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

            }
            else { return BadRequest(); }


        }

        #region [- ProductExists -]
        private bool ProductExists(Guid id)
        {
            return _customerApplicationService.Equals(id) != null;
        }
        #endregion

        #endregion

        #region [- Delete() -]
        [HttpPost]
        public async Task<IActionResult> Delete([FromBody]DeleteCustomerDto deleteCustomerDto)
        {
            Guard_ProductService();
            if (deleteCustomerDto != null)
            {
                await _customerApplicationService.Delete(deleteCustomerDto);
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region [- Guard_ProductService() -]
        public ObjectResult Guard_ProductService()
        {
            if (_customerApplicationService == null)
            {
                return Problem($"{nameof(_customerApplicationService)} is null");
            }
            return null;
        }
        #endregion
    }
}
