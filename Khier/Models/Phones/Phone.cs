namespace Khier.Models
{
    public class Phone
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; }
        // Navigation Properties
        public int CaseEntityId { get; set; }
        public virtual CaseEntity CaseEntity { get; set; }
    }
}
