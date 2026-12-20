using System.ComponentModel.DataAnnotations.Schema;

namespace Gym_Management.Entities
{
    public class Membership : BaseEntity
    {
        public int PlanId { get; set; }
        public Plan Plan { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "Upcoming" : EndDate < DateTime.Now ? "Expired" : "Active";
        [NotMapped]
        public bool IsActive => EndDate > DateTime.Now;
    }
}
