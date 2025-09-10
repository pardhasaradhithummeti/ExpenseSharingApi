using ExpenseSharingApi.Data;
using ExpenseSharingApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseSharingApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // ✅ Only logged-in users can access
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ Get all non-admin users with their assigned groups
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Where(u => !u.IsAdmin)
                .Include(u => u.GroupMembers)
                    .ThenInclude(gm => gm.Group)
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Email,
                    Groups = u.GroupMembers.Select(gm => gm.Group.Name).ToList()
                })
                .ToListAsync();

            return Ok(users);
        }

        // ✅ Get single user by Id with their groups
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.GroupMembers)
                    .ThenInclude(gm => gm.Group)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return NotFound();

            return Ok(new
            {
                user.Id,
                user.Username,
                user.Email,
                user.IsAdmin,
                Groups = user.GroupMembers.Select(gm => gm.Group.Name).ToList()
            });
        }

        // ✅ Get all groups a user belongs to
        [HttpGet("{id}/groups")]
        public async Task<IActionResult> GetGroupsForUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.GroupMembers)
                    .ThenInclude(gm => gm.Group)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound(new { message = "User not found." });

            var groups = user.GroupMembers
                .Select(gm => new
                {
                    gm.Group.Id,
                    gm.Group.Name,
                    MemberCount = gm.Group.GroupMembers.Count
                })
                .ToList();

            return Ok(groups);
        }

    }
}
