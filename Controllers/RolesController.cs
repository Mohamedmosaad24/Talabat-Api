using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Talabat.Data;
using Talabat.Models;

namespace Talabat.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        public ApplicationDbContext _context;
        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Getallroles()
        {
            var roles = await _context.Roles.ToListAsync();
            return Ok(roles);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Getrolesbyid(int id)
        {
            var roles = await _context.Roles.FindAsync(id);
            if (roles == null)
                return NotFound($"Id:{id} is not found");
            return Ok(roles);
        }
        [HttpPost]
        public async Task<IActionResult> Addroles([FromBody] string name)
        {
            var roles = new Roles
            {
                RoleName = name
            };
            await _context.Roles.AddAsync(roles);
            await _context.SaveChangesAsync();
            return Ok(roles);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Updateroles(int id, [FromBody] string name)
        {
            var roles = await _context.Roles.SingleOrDefaultAsync(g => g.Id == id);
            if (roles == null)
                return NotFound($"Id:{id} is not found");
            roles.RoleName = name;
            _context.Update(roles);
            await _context.SaveChangesAsync();
            return Ok(roles);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deleteroles(int id)
        {
            var roles = await _context.Roles.FindAsync(id);
            if (roles == null)
                return NotFound($"Id:{id} is not found");
            _context.Roles.Remove(roles);
            await _context.SaveChangesAsync();
            return Ok(roles);
        }
    }
}
