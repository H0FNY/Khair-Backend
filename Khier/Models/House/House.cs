namespace Khier.Models
{
    public class House 
    {
        public int Id { get; set; }
        public bool IsRented { get; set; }
        public int? RentAmount { get; set; }
        public string? Notes { get; set; }

        // Navigation Properties
        public int CaseEntityId { get; set; }
        public virtual CaseEntity CaseEntity { get; set; }
    }
}
