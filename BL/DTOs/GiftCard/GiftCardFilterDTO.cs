using System;

namespace BL.DTOs.GiftCard
{
    public class GiftCardFilterDTO
    {
        public string? Name { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }
}
