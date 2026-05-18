using DAL.Enums;
using DAL.Models;

namespace Infrastructure.Repository
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<(IEnumerable<Order> Items, int TotalCount)> GetFilteredAsync(
            List<int>? userIds,
            List<OrderStatus>? statuses,
            List<PaymentStatus>? paymentStatuses,
            DateTime? fromDate,
            DateTime? toDate,
            int pageNumber,
            int pageSize);

        Task<Order?> GetByIdWithItemsAsync(int id);
    }
}