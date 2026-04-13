using Khier.Models;

namespace Khier.Repository
{
    public class UserRepo : BaseRepo<User>
    {
        public UserRepo(KhierContext _context) : base(_context)
        {
        }
    }
}
