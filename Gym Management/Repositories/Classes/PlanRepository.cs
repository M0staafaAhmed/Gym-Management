using Gym_Management.Contexts;
using Gym_Management.Entities;
using Gym_Management.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _context;

        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken CT)
        {
            return await _context.Plans.ToListAsync(CT);
        }

        public async Task<Plan> GetPlanByIdAsync(int id, CancellationToken CT)
        {
            return await _context.Plans.FindAsync([id], CT);
        }

        public async Task<int> UpdateAsync(CancellationToken CT)
        {
            try
            {
                return await _context.SaveChangesAsync(CT);
            }catch(Exception ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
