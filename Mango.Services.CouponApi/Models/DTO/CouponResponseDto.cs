namespace Mango.Services.CouponApi.Models.DTO
{
    public class CouponResponseDto
    {
        public int? CouponId { get; set; }
        public string CouponName { get; set; }
        public double DiscountAmount { get; set; }
        public int MinAmount { get; set; }
    }
}
