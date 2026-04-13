namespace Khier.DTO
{
    public class HouseCardDTO
    {
        public int Id { get; set; }
        public bool IsRented { get; set; }
        public int? RentAmount { get; set; }
        public string? Notes { get; set; }
    }
}
