using Server.Models;

namespace Server.Interfaces
{
    public interface ILeaveService
    {
        Task<Leave> ApplyLeaveAsync(Leave newLeave);
        Task<List<Leave>> GetLeavesAsync();
    }
}