namespace Khier.Models
{
    public class Aid
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public string? Notes { get; set; }
        public DateTime Date { get; set; }= DateTime.UtcNow;

        // Navigation Properties
        public int CaseEntityId { get; set; }
        public virtual CaseEntity CaseEntity { get; set; }
        public string UserId { get; set; }
        public virtual User User { get; set; }
    }
}
