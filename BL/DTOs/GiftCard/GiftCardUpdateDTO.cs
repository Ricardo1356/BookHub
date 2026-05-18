namespace BL.DTOs.GiftCard
{
    public class GiftCardUpdateDTO
    {
        public required string Name { get; set; }
        public decimal Amount { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
    }
}
