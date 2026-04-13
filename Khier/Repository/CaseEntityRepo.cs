using Khier.Models;

namespace Khier.Repository
{
    public class CaseEntityRepo : BaseRepo<CaseEntity>
    {
        public CaseEntityRepo(KhierContext _context) : base(_context)
        {
        }
    }
}
