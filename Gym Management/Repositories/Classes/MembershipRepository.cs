
using Gym_Management.Contexts;
using Gym_Management.Entities;
using Gym_Management.Repositories.Interfaces;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _context;

        public MembershipRepository(GymDbContext context)
        {
            _context = context;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken CT = default) => await _context.Memberships.AnyAsync(predicate, CT);
    }
}
