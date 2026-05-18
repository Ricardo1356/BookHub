using DAL.Models;

namespace Infrastructure.Repository
{
    public interface IGiftCardRepository : IRepository<GiftCard>
    {
        Task<GiftCard?> GetByIdWithCouponsAsync(int id);
        Task<bool> ExistsAsync(string name);
        Task<bool> ExistsAsync(int id, string name);
        Task<(IEnumerable<GiftCard> Items, int TotalCount)> GetFilteredAsync(
            string? name,
            DateTime? validFrom,
            DateTime? validTo,
            int pageNumber,
            int pageSize);
    }
}
