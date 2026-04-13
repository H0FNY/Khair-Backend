namespace Khier.DTO
{
    public class CaseEntityProfileDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SSNID { get; set; }
        public string Address { get; set; }
        public string Education { get; set; }
        public string Work { get; set; }
        public string Status { get; set; }// الحالة الاجتماعية
        public string? Notes { get; set; } // ملاحظات إضافية
        public string Need { get; set; } // الاحتياجات الخاصة بالحالة (مثل: طعام، ملابس، علاج، تعليم، إلخ)
        public string Category { get; set; }// فئة الحالة (مثل: فقير، معاق، أرملة، يتيم، إلخ)
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string ProfileImageUrl { get; set; }

        public HouseCardDTO Houses { get; set; } = new HouseCardDTO();
        public List<FamilyCardDTO> Families { get; set; } = new List<FamilyCardDTO>();
        public List<IncomeCardDTO> Incomes { get; set; } = new List<IncomeCardDTO>();
        public List<PhoneCardDTO> Phones { get; set; } = new List<PhoneCardDTO>();
        public List<AidCardDTO> Aids { get; set; } = new List<AidCardDTO>();
        public List<ImageDTO> Images { get; set; } = new List<ImageDTO>();
        public List<SpendCardDTO> Spends { get; set; } = new List<SpendCardDTO>();
    }
}
