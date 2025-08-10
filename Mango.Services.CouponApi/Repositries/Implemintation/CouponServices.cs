using Mango.Services.CouponApi.Data;
using Mango.Services.CouponApi.Repositries.Interface;
using Microsoft.EntityFrameworkCore;
using Mango.Services.CouponApi.Models;
namespace Mango.Services.CouponApi.Repositries.Implemintation;

public class CouponServices:ICoupon

{
    private readonly AppDbcontext Context;
    public CouponServices(AppDbcontext Context)
    {
        this.Context = Context;
    }

    public async Task<Coupon> createCoupon(Coupon coupon)
    {
        try
        {
            await Context.Coupons.AddAsync(coupon);
            await Context.SaveChangesAsync();
            return coupon;
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine("DB ERROR: " + ex.Message);
            if (ex.InnerException != null)
                Console.WriteLine("Inner DB Error: " + ex.InnerException.Message);
            throw;
        }
    }

    public async Task<bool> deletecoupon(int id)
    {
        var data =await Context.Coupons.FindAsync(id);
        if(data == null)
        {
            return false ;
        }
         Context.Coupons.Remove(data);
        await Context.SaveChangesAsync();
        return true;
    }

    public async Task<Coupon> GetCouponById(int id)
    {
        var  couon = await Context.Coupons.FirstOrDefaultAsync(x=> x.CouponId == id);
        return couon;
    }

    public async Task<IEnumerable<Coupon>> GetCoupons()
    {
        return await Context.Coupons.ToListAsync();
    }

    public async Task<Coupon?> GetCouponsByName(string Name)
    {
        var coupon=await Context.Coupons.FirstOrDefaultAsync(x=>x.CouponName.ToLower() == Name.ToLower());
        return coupon;
    }

    public async Task<Coupon> updateCoupon(Coupon coupon)
    {
         var data =await Context.Coupons.FindAsync(coupon.CouponId);
        if (data == null)
        {
            return null;
        }
        data.CouponName = coupon.CouponName;
        data.MinAmount = coupon.MinAmount;
        data.DiscountAmount = coupon.DiscountAmount;
        await Context.SaveChangesAsync();
        return coupon;
    }
}
