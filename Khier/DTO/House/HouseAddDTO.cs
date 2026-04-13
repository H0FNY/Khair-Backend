namespace Khier.DTO
{
    public class HouseAddDTO
    {
        public bool IsRented { get; set; }
        public int? RentAmount { get; set; }
        public string? Notes { get; set; }
        public int CaseEntityId { get; set; }
    }
}
