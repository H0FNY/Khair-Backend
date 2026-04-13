using Khier.Models;

namespace Khier.Repository
{
    public class SpendRepo : BaseRepo<Spend>
     {
        public SpendRepo(KhierContext _context) : base(_context)
        {
        }
    }
}
