using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Talabat.Data;
using Talabat.Dtos;
using Talabat.IServices;
using Talabat.Models;
using Talabat.Services;

namespace Talabat.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        //private readonly IMapper _mapper;

        //public ProductsController(IMapper mapper)
        //{
        //    _mapper = mapper;
        //}

        private readonly IProductsService _productsService;
        public ProductsController(IProductsService productsService)
        {
            _productsService = productsService;
        }

        [HttpGet]
        public async Task<IActionResult> Getallproduct()
        {
            var products = await _productsService.GetAllProducts();
            return Ok(products);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Getproductbyid(int id)
        {
            var product = await _productsService.GetProductById(id);
            if (product == null)
                return NotFound($"Id:{id} is not found");
            return Ok(product);
        }
        [HttpPost]
        public async Task<IActionResult> Addproduct([FromBody] Productdto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Quantity = dto.Quantity,
                Image = dto.Image,
                CategoryId = dto.CategoryId
            };
            await _productsService.AddProduct(product);
            return Ok(product);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Updateproduct(int id, [FromBody] Productdto dto)
        {
            var product = await _productsService.GetProductById(id);
            if (product == null)
                return NotFound($"Id:{id} is not found");
            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Quantity = dto.Quantity;
            product.Image = dto.Image;
            product.CategoryId = dto.CategoryId;
            _productsService.UpdateProduct(product);
            return Ok(product);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deleteproduct(int id)
        {
            var product = await _productsService.GetProductById(id);
            if (product == null)
                return NotFound($"Id:{id} is not found");
            _productsService.DeleteProduct(product);
            return Ok(product);
        }
    }
}
