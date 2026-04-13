using Khier.Models;

namespace Khier.Repository
{
    public class PhoneRepo : BaseRepo<Phone>
    {
        public PhoneRepo(KhierContext _context) : base(_context)
        {
        }
    }
}
