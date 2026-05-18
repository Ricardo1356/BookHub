using DAL.Data;
using DAL.Enums;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class OrderRepository : BaseRepository<Order>, IOrderRepository
    {
        public OrderRepository(DBContext context) : base(context)
        {
        }

        public override async Task<Order?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(o => o.GiftCardCoupon!)
                .ThenInclude(c => c.GiftCard)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<(IEnumerable<Order> Items, int TotalCount)> GetFilteredAsync(
            List<int>? userIds, List<OrderStatus>? statuses, List<PaymentStatus>? paymentStatuses, DateTime? fromDate, DateTime? toDate,
            int pageNumber, int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (userIds != null && userIds.Any())
            {
                query = query.Where(o => userIds.Contains(o.UserId));
            }
            if (statuses != null && statuses.Any())
            {
                query = query.Where(o => statuses.Contains(o.Status));
            }
            if (paymentStatuses != null && paymentStatuses.Any())
            {
                query = query.Where(o => paymentStatuses.Contains(o.PaymentStatus));
            }
            if (fromDate != null)
            {
                query = query.Where(o => o.OrderDate >= fromDate);
            }
            if (toDate != null)
            {
                query = query.Where(o => o.OrderDate <= toDate);
            }

            var totalCount = await query.CountAsync();

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (orders, totalCount);
        }

        public async Task<Order?> GetByIdWithItemsAsync(int id)
        {
            return await _dbSet
                .Include(o => o.Items)
                .Include(o => o.GiftCardCoupon!)
                .ThenInclude(c => c.GiftCard)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public override async Task DeleteAsync(int id)
        {
            var order = await _dbSet.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
            if (order != null)
            {
                _context.OrderItems.RemoveRange(order.Items);
                _dbSet.Remove(order);
                await _context.SaveChangesAsync();
            }
        }
    }
}