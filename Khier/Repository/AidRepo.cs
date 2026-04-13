using Khier.Models;

namespace Khier.Repository
{
    public class AidRepo : BaseRepo<Aid>
    {
        public AidRepo(KhierContext _context) : base(_context)
        {
        }
    }
}
