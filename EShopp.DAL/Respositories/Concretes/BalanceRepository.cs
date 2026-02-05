using EShopp.DAL.Context;
using EShopp.DAL.Respositories.Abstacts;
using EShopp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace EShopp.DAL.Respositories.Concretes
{
    public class BalanceRepository : GenericRepository<Balance>, IBalanceRepository
    {
        public BalanceRepository(EShoppDbContext context) : base(context) { }

        public async Task<Balance> GetBalanceAsync()
        {
            var balance = await _context.Set<Balance>().FirstOrDefaultAsync();
            if (balance == null)
            {
                balance = new Balance { TotalAmount = 50000 };
                await _context.Set<Balance>().AddAsync(balance);
                await _context.SaveChangesAsync();
            }
            return balance;
        }
    }
}