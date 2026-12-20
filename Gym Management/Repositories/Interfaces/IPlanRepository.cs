using Gym_Management.Entities;

namespace Gym_Management.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken CT);
        Task<Plan> GetPlanByIdAsync(int id, CancellationToken CT);
        Task<int> UpdateAsync(CancellationToken CT);
    }
}
