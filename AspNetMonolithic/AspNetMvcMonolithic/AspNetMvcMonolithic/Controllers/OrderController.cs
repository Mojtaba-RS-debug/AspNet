using AspNetMvcMonolithic.ApplicationService.Services.Contracts;
using AspNetMvcMonolithic.ApplicationServices.Dtos.CustomerDtos;
using AspNetMvcMonolithic.ApplicationServices.Dtos.OrderDtos;
using AspNetMvcMonolithic.ApplicationServices.Services;
using AspNetMvcMonolithic.ApplicationServices.Services.Contracts;
using AspNetMvcMonolithic.Controllers.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;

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

        #region [- Post() -]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostOrderDto postOrderDto)
        {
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
            if (deleteOrderDto != null)
            {
                await _orderApplicationService.Delete(deleteOrderDto);
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region [- GetByCustomerId() -]
        public async Task<IActionResult> GetByCustomerId([FromBody]PostCustomerId postCustomerId)
        {
            if (postCustomerId.CustomerId == Guid.Empty)
            {
                return NotFound();
            }
            Console.WriteLine("C");
            var getAllRespons = await _orderApplicationService.GetByCustomerId(postCustomerId);
            var respons = getAllRespons.Value.GetOrderDtos;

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

    }
}
