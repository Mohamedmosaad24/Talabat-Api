using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Talabat.Data;
using Talabat.Dtos;
using Talabat.Models;

namespace Talabat.Controllers
{

    [Route("api/[controller]")]
    [ApiController]

    public class UsersController : ControllerBase
    {
        public ApplicationDbContext _context;
        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Getalluser()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Getuserbyid(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }
        [HttpPost]
        public async Task<IActionResult> Createuser([FromBody] Userdto dto)
        {
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                RoleId = dto.RoleId
            };
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }
        [HttpPut ("{id}")]
        public async Task<IActionResult> Updateuser(int id,[FromBody] Userdto dto)
        {   
            var user = await _context.Users.SingleOrDefaultAsync(g=>g.Id==id);
            if (user == null)
                return NotFound();
            user.Name = dto.Name;
            user.Email = dto.Email;
            user.Password = dto.Password;
            user.PhoneNumber = dto.PhoneNumber;
            user.Address = dto.Address;
            user.RoleId = dto.RoleId;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deleteuser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }

    }
}
