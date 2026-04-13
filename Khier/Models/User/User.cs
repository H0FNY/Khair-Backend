using Microsoft.AspNetCore.Identity;

namespace Khier.Models
{
    public class User : IdentityUser
    {
        public string Name { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string Address { get; set; }
        public bool IsAuth { get; set; } = true;


        // Navigation Properties
        public virtual ICollection<CaseEntity>? Cases { get; set; } = new List<CaseEntity>();
        public virtual ICollection<Aid>? Aids { get; set; } = new List<Aid>();

    }
}
