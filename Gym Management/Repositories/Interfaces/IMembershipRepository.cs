using Gym_Management.Entities;
using System.Linq.Expressions;

namespace Gym_Management.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken CT = default);
    }
}
