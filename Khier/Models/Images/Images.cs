namespace Khier.Models
{
    public class Images
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }

        // Navigation Properties
        public int CaseEntityId { get; set; }
        public virtual CaseEntity CaseEntity { get; set; }
    }
}
