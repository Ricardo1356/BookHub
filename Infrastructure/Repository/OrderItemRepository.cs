using DAL.Data;
using DAL.Models;

namespace Infrastructure.Repository
{
    public class OrderItemRepository : BaseRepository<OrderItem>, IOrderItemRepository
    {
        public OrderItemRepository(DBContext context) : base(context) { }
    }
}