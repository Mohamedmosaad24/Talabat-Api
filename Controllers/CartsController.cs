using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Talabat.Data;
using Talabat.Dtos;
using Talabat.IServices;
using Talabat.Models;

namespace Talabat.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartsController : ControllerBase
    {
        private readonly ICartsService _cartsService;
        public CartsController(ICartsService cartsService)
        {
            _cartsService = cartsService;
        }

        [HttpGet]
        public async Task<IActionResult> Getallcart()
        {
            var carts = await _cartsService.GetAllCarts();
            return Ok(carts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Getcartbyid(int id)
        {
            var cart = await _cartsService.GetCartsById(id);
            if (cart == null)
                return NotFound($"Id:{id} is not found");
            return Ok(cart);
        }

        [HttpPost]
        public async Task<IActionResult> Addcart([FromBody] Cartdto dto)
        {
            var cart = new Cart
            {
                UserId = dto.UserId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                Price = dto.Price
            };
            await _cartsService.AddCarts(cart);
            return Ok(cart);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Updatecart(int id, [FromBody] Cartdto dto)
        {
            var cart = await _cartsService.GetCartsById(id);
            if (cart == null)
                return NotFound($"Id:{id} is not found");

            cart.UserId = dto.UserId;
            cart.ProductId = dto.ProductId;
            cart.Quantity = dto.Quantity;
            cart.Price = dto.Price;

            _cartsService.UpdateCarts(cart);
            return Ok(cart);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletecart(int id)
        {
            var cart = await _cartsService.GetCartsById(id);
            if (cart == null)
                return NotFound($"Id:{id} is not found");

            _cartsService.DeleteCarts(cart);
            return Ok(cart);
        }
    }
}
