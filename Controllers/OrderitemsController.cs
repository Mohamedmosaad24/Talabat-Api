using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Talabat.Data;
using Talabat.Dtos;
using Talabat.IServices;
using Talabat.Migrations;
using Talabat.Models;

namespace Talabat.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderitemsController : ControllerBase
    {
        public readonly IOrderitemsService _orderitemsService;
        public OrderitemsController (IOrderitemsService orderitemsService)
        {
            _orderitemsService = orderitemsService;
        }
        [HttpGet]
        public async Task<IActionResult> Getallorderitems()
        {
            var orderitems = await _orderitemsService.GetAllOrderItems(); 
            return Ok(orderitems); 
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Getorderitemsbyid(int id)
        { 
            var orderitems = await _orderitemsService.GetOrderItemById(id);
            if (orderitems == null)
                return NotFound($"Id:{id} is not found");
            return Ok(orderitems);
        }
        [HttpPost]
        public async Task<IActionResult> Addorderitems([FromBody] Orderitemdto dto)
        {
            var orderitems = new OrderItem
            {
                OrderId = dto.OrderId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                Price = dto.Price
            };
            await _orderitemsService.AddOrderItem(orderitems);
            return Ok(orderitems);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Updateorderitems(int id, [FromBody] Orderitemdto dto)
        {
            var orderitems = await _orderitemsService.GetOrderItemById(id);
            if (orderitems == null)
                return NotFound($"Id:{id} is not found");
            orderitems.OrderId = dto.OrderId;
            orderitems.ProductId = dto.ProductId;
            orderitems.Quantity = dto.Quantity;
            orderitems.Price = dto.Price;
            _orderitemsService.UpdateOrderItem(orderitems);
            return Ok(orderitems);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deleteorderitems(int id)
        {
            var orderitems = await _orderitemsService.GetOrderItemById(id);
            if (orderitems == null)
                return NotFound($"Id:{id} is not found");
            _orderitemsService.DeleteOrderItem(id);
            return Ok(orderitems);
        }
    }
}
