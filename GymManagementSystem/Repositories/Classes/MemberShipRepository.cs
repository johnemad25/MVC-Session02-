using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberShipRepository : IMembershipRepository
    {

        private readonly GymDbContext _context;

        public MemberShipRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.MemberShips.AnyAsync(predicate, ct);
        }
    }
}
