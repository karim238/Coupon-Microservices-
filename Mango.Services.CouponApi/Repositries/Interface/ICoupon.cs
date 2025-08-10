using Mango.Services.CouponApi.Models;

namespace Mango.Services.CouponApi.Repositries.Interface
{
    public interface ICoupon
    {
        Task<IEnumerable<Coupon>> GetCoupons();
        Task<Coupon?> GetCouponById(int id);
        Task<Coupon?> GetCouponsByName(String Name);
        Task<Coupon>createCoupon(Coupon coupon);
        Task<Coupon> updateCoupon(Coupon coupon);
        Task<bool> deletecoupon(int id);
    }
}
