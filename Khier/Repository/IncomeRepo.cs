using Khier.Models;

namespace Khier.Repository
{
    public class IncomeRepo : BaseRepo<Income>
    {
        public IncomeRepo(KhierContext _context) : base(_context)
        {
        }
    }
}
