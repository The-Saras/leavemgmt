using Server.Models;
using Server.Data;
using Server.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Server.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly List<Leave> _leaves = new();
        private readonly AppDbContext _context;

        public LeaveService(AppDbContext context)
        {
            _context = context;
        }
        public List<Leave> GetAll()
        {
            return _leaves;
        }

        public async Task<List<Leave>> GetLeavesAsync()
        {
            return await _context.Leaves.ToListAsync();
        }

        public async Task<Leave> ApplyLeaveAsync(Leave newLeave)
        {

            newLeave.Status = "Pending";
            _context.Leaves.Add(newLeave);
            await _context.SaveChangesAsync();
            return await _context.Leaves
                .Include(l => l.User)
                .FirstAsync(l => l.Id == newLeave.Id);
        }
    }
}