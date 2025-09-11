using ExpenseSharingApi.Data;
using ExpenseSharingApi.DTOs;
using ExpenseSharingApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace ExpenseSharingApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupController : ControllerBase
    {
        private readonly IGroupService _groupService;
        // Changed type from Group to your DbContext (assumed name: ExpenseSharingDbContext)
        private readonly ApplicationDbContext db;

        // Changed constructor parameter from Group to ExpenseSharingDbContext
        public GroupController(IGroupService groupService, ApplicationDbContext db)
        {
            _groupService = groupService;
            this.db = db;
        }
        [HttpPost("CreateGroup")]
        public IActionResult CreateGroup([FromBody] GroupCreateDto groupDto)
        {
            if (groupDto == null)
            {
                return BadRequest("Group data is required.");
            }
            var group = _groupService.AddGroup(groupDto);
            return Ok(group);
        }
        [HttpGet("Getallgroups")]
        public IActionResult GetAllGroups()
        {
            var groupsList = _groupService.GetAllGroups();
            if (groupsList == null)
            {
                return BadRequest("No groups are available");
            }
            return Ok(groupsList);
        }

        [HttpGet("{id}")]
        public IActionResult GetGroupById(int id)
        {
            var group = db.Groups
                .Where(g => g.Id == id)
                .Select(g => new
                {
                    g.Id,
                    g.Name,
                    g.Description,
                    Members = g.GroupMembers.Select(ug => new
                    {
                        ug.User.Id,
                        ug.User.Username,
                        ug.User.Email
                    }).ToList()
                })
                .FirstOrDefault();

            if (group == null)
            {
                return NotFound("Group not found.");
            }

            return Ok(group);
        }



        [HttpPost("AddUserToGroup")]
        public IActionResult AddUserToGroup([FromBody] AssignUserDto dto)
        {
            if (dto == null)
            {
                return BadRequest("Data is required.");
            }
            try
            {
                _groupService.AddUserToGroup(dto.email, dto.groupName);
                return Ok("User added to group successfully.");
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while adding the user to the group.");
            }
        }

        [HttpGet("GetGroupMembers/{id}")]
        public IActionResult GetGroupMembers(int id)
        {
            var userList = _groupService.GetUserByGroupId(id);
            return Ok(userList);
        }
    }
}
