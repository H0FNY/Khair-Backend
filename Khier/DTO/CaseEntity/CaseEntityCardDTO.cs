namespace Khier.DTO
{
    public class CaseEntityCardDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Education { get; set; }
        public string Work { get; set; }
        public string Status { get; set; }// الحالة الاجتماعية
        public string Category { get; set; }// فئة الحالة (مثل: فقير، معاق، أرملة، يتيم، إلخ)
        public int FamilyCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string ProfileImageUrl { get; set; }
    }
}
