namespace Khier.DTO
{
    public class CaseEntityAddDTO
    {
        public string Name { get; set; }
        public string SSNID { get; set; }
        public string Address { get; set; }
        
        public string Education { get; set; }
        public string Work { get; set; }
        public string Status { get; set; }// الحالة الاجتماعية
        public string? Notes { get; set; } // ملاحظات إضافية
        public string Need { get; set; } // الاحتياجات الخاصة بالحالة (مثل: طعام، ملابس، علاج، تعليم، إلخ)
        public string Category { get; set; }// فئة الحالة (مثل: فقير، معاق، أرملة، يتيم، إلخ)
        
        public string UserId { get; set; }
        
    }
}
