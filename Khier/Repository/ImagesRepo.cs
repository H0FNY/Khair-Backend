using Khier.Models;

namespace Khier.Repository
{
    public class ImagesRepo : BaseRepo<Images>
    {
        public ImagesRepo(KhierContext _context) : base(_context)
        {
        }
    }
}
