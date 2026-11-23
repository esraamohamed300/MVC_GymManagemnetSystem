using System.ComponentModel.DataAnnotations.Schema;

namespace Session2.Entities
{
    public class Membership : BaseEntity
    {
        public int MemberId { get; set; }

        public Member Member { get; set; } = default!;

        public int PlanId { get; set; }

        public Plan Plan { get; set; } = default!;
        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "UpComing" 
                               : EndDate > DateTime.Now ? "Active" 
                                : "Expired";

        [NotMapped]
        public bool IsActive => EndDate > DateTime.Now;
    }
}
