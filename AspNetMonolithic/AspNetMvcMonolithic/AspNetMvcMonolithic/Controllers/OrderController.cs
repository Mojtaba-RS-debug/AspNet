using AspNetMvcMonolithic.ApplicationService.Services.Contracts;
using AspNetMvcMonolithic.ApplicationServices.Dtos.CustomerDtos;
using AspNetMvcMonolithic.ApplicationServices.Dtos.OrderDtos;
using AspNetMvcMonolithic.ApplicationServices.Services;
using AspNetMvcMonolithic.ApplicationServices.Services.Contracts;
using AspNetMvcMonolithic.Controllers.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetMvcMonolithic.Controllers
{
    public class OrderController : Controller
    {
        #region [- private Fileds -]
        private readonly IOrderApplicationService _orderApplicationService;
        #endregion

        #region [- ctor() -]
        public OrderController(IOrderApplicationService orderApplicationService)
        {
            _orderApplicationService = orderApplicationService;
        }
        #endregion

        #region [- ShowOrders() -]
        public async Task<IActionResult> ShowOrders()
        {

            return View();
        }
        #endregion

        #region [- Index() -]
        public async Task<IActionResult> Index()
        {

            return View();
        }
        #endregion

        #region [- Post() -]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostOrderDto postOrderDto)
        {

            Guard_ProductService();
            if (ModelState.IsValid)
            {
                var product = await _orderApplicationService.Post(postOrderDto);
                return product.IsSuccessfull ? Ok() : BadRequest();
            }
            else
            {
                return BadRequest();
            }
        }
        #endregion

        #region [- Put() -]
        [HttpPost]
        public async Task<IActionResult> Put([FromBody] PutOrderDto putOrderDto)
        {

            Guard_ProductService();

            if (ModelState.IsValid)
            {
                try
                {
                    var product = await _orderApplicationService.Put(putOrderDto);
                    return product.IsSuccessfull ? Ok() : BadRequest();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(putOrderDto.Id))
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
            return _orderApplicationService.Equals(id) != null;
        }
        #endregion
        #endregion

        #region [- Delete() -]
        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] DeleteOrderDto deleteOrderDto)
        {
            Guard_ProductService();
            if (deleteOrderDto != null)
            {
                await _orderApplicationService.Delete(deleteOrderDto);
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region [- GetAll() -]
        public async Task<IActionResult> GetAll(Guid id)
        {
            if (id == Guid.Empty)
            {
                return NotFound();
            }

            var getAllRespons = await _orderApplicationService.SelectById(id);
            var respons = getAllRespons.Value.GetAllOrderDtosList;

            if (respons == null)
            {
                return NotFound();
            }

            return Json(respons);
        }
        #endregion

        #region [- GetTitalPrice() -]
        [HttpPost]
        public IActionResult GetTotalPrice([FromBody] OrderViewModel orderViewModel)
        {
            return Json(new { total = orderViewModel.TotalPrice });
        } 
        #endregion

        #region [- Gurd_ProductService() -]
        public ObjectResult Guard_ProductService()
        {
            if (_orderApplicationService == null)
            {
                return Problem($"{nameof(_orderApplicationService)} is null");
            }
            return null;
        }
        #endregion
    }
}
