namespace Khier.DTO
{
    public class AidBulkAddDTO
    {
        public string Description { get; set; }
        public string? Notes { get; set; }
        public List<int> CaseEntityIds { get; set; } = new List<int>();
        public string UserId { get; set; }
    }
}