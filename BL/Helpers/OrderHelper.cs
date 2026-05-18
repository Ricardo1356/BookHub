using DAL.Models;

namespace BL.Helpers
{
    public static class OrderHelper
    {
        public static void RecalculateTotal(this Order order)
        {
            if (order?.Items == null)
            {
                return;
            }

            var subtotal = order.Items.Sum(i => i.Quantity * i.UnitPrice);

            var discount = 0m;
            if (order.GiftCardCoupon?.GiftCard != null)
            {
                discount = order.GiftCardCoupon.GiftCard.Amount;
            }

            // Order total price cannot be negative -> Discard the resut of the coupoon
            order.TotalAmount = Math.Max(0, subtotal - discount);
        }
    }
}
