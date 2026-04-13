using Khier.Models;

namespace Khier.Repository
{
    public class FamilyRepo : BaseRepo<Families>
    {
        public FamilyRepo(KhierContext _context) : base(_context)
        {
        }
    }
}
