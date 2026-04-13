namespace Khier.DTO
{
    public class AidCardDTO
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public string? Notes { get; set; }
        public DateTime Date { get; set; }

        // Navigation Properties
        public int CaseEntityId { get; set; }
        public string CaseEntityName { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string ProfileImageUrl { get; set; }
    }
}
