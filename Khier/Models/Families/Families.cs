namespace Khier.Models
{
    public class Families
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SSNID { get; set; }
        public string Relation { get; set; }
        public string Education { get; set; }
        public string Work { get; set; }
        public string Status { get; set; }
        public string? Notes { get; set; }

        // Navigation Properties
        public int CaseEntityId { get; set; }
        public virtual CaseEntity CaseEntity { get; set; }
    }
}
