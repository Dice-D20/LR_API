using Club_Org.Models;

namespace Club_Org.DTOs
{
    public class MembershipDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public MembershipRole Role { get; set; } 
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}
