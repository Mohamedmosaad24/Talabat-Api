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
    public class CategorysController : ControllerBase
    {
        public ICategoresService _categoresService;
        public CategorysController(ICategoresService categoresService)
        {
            _categoresService = categoresService;
        }

        [HttpGet]
        public async Task<IActionResult> Getallcategory()
        {
            var categorys = await _categoresService.GetAllCategories();
            return Ok(categorys);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Getcategorybyid(int id)
        {
            var category = await _categoresService.GetCategoryById(id);
            if (category == null)
                return NotFound($"Id:{id} is not found");
            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> Addcategory([FromBody] Categorydto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
            };
            await _categoresService.AddCategory(category);
            return Ok(category);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Updatecategory(int id, [FromBody] Categorydto dto)
        {
            var category = await _categoresService.GetCategoryById(id);
            if (category == null)
                return NotFound($"Id:{id} is not found");

            category.Name = dto.Name;
           _categoresService.UpdateCategory(category);
            return Ok(category);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletecategory(int id)
        {
            var category = await _categoresService.GetCategoryById(id);
            if (category == null)
                return NotFound($"Id:{id} is not found");

            _categoresService.DeleteCategory(category);
            return Ok($"Category with Id:{id} has been deleted");
        }
    }
    }