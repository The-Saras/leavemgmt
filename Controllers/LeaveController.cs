using Microsoft.AspNetCore.Mvc;
using Server.Models;
using Server.Services;
using Server.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;


namespace Server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _leaveService;

        public LeaveController(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var leaves = await _leaveService.GetLeavesAsync();
            return Ok(leaves);
        }


        [HttpPost]
        public async Task<IActionResult> ApplyLeave([FromBody] Leave newLeave)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("User ID not found in token");
            }
            newLeave.UserId = int.Parse(userId);
            var createdLeave = await _leaveService.ApplyLeaveAsync(newLeave); 
            return Ok(createdLeave); 
        }

    }
}