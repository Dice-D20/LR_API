namespace Club_Org.DTO
{
    public class ClubDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string Type { get; set; } = null!;
        public int MaxMembers { get; set; } = 50;
        public Guid? CategoryId { get; set; }
    }
}