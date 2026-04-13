namespace Khier.Models
{
    public class CaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SSNID { get; set; } 
        public string Address { get; set; }
        //public int Age { get; set; }
        public string Education { get; set; }
        public string Work { get; set; }
        public string Status { get; set; }// الحالة الاجتماعية
        public string? Notes { get; set; } // ملاحظات إضافية
        public string Need { get; set; } // الاحتياجات الخاصة بالحالة (مثل: طعام، ملابس، علاج، تعليم، إلخ)
        public string Category { get; set; }// فئة الحالة (مثل: فقير، معاق، أرملة، يتيم، إلخ)
        public DateTime CreatedAt { get; set; }= DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }= DateTime.UtcNow;


        // Navigation Properties
        public string UserId { get; set; }
        public virtual User User { get; set; }
        public virtual House? House { get; set; }
        public virtual ICollection<Images>? Images { get; set; } = new List<Images>();
        public virtual ICollection<Families>? Families { get; set; } = new List<Families>();
        public virtual ICollection<Aid>? Aids { get; set; } = new List<Aid>();
        public virtual ICollection<Income>? Incomes { get; set; } = new List<Income>();
        public virtual ICollection<Spend>? Spends { get; set; } = new List<Spend>();
        public virtual ICollection<Phone>? Phones { get; set; } = new List<Phone>();

    }
}
