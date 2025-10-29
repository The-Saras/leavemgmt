using Microsoft.AspNetCore.Mvc;
using Server.Models;
using Server.Services;
using Server.Interfaces;


namespace Server.Controllers
{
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
            var createdLeave = await _leaveService.ApplyLeaveAsync(newLeave); 
            return Ok(createdLeave); 
        }

    }
}