namespace Khier.Models
{
    public class Income
    {
        public int Id { get; set; }
        public int Value { get; set; }
        public string? Notes { get; set; }

        // Navigation Properties
        public int CaseEntityId { get; set; }
        public virtual CaseEntity CaseEntity { get; set; }
    }
}
