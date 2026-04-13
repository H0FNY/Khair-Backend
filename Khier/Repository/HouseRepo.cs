using Khier.Models;

namespace Khier.Repository
{
    public class HouseRepo : BaseRepo<House>
    {
        public HouseRepo(KhierContext _context) : base(_context)
        {
        }
    }
}
