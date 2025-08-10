using AutoMapper;
using Mango.Services.CouponApi.Models;
using Mango.Services.CouponApi.Models.DTO;
using Mango.Services.CouponApi.Repositries.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mango.Services.CouponApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponApiController : ControllerBase
    {
        private readonly ICoupon coupons;
        private readonly ResponseDto responseDto;
        private  IMapper _mapper;
        public CouponApiController(ICoupon coupons,IMapper mapper)
        {
            this.coupons = coupons;
            responseDto = new ResponseDto();
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> getAllCoupons()
        {
            try
            {
                var data = await coupons.GetCoupons();
                 
                
                var my_list = new List<CouponResponseDto>();
                /*foreach (var item in data)
                {
                    my_list.Add(new CouponResponseDto
                    {
                        CouponId = item.CouponId,
                        CouponName = item.CouponName,
                        DiscountAmount = item.DiscountAmount,
                        MinAmount = item.MinAmount,
                    });
                }*/
                responseDto.Result = _mapper.Map<IEnumerable<CouponResponseDto>>(data);
                return Ok(responseDto);
            }
            catch (Exception ex)
            {
                responseDto.Message = ex.Message;
                responseDto.IsSuccess = false;
                return Ok(responseDto);
            }
        }
        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> getcouponbyid(int id)
        {
            try
            {
                var mycoupon = await coupons.GetCouponById(id);

                if(mycoupon == null)
                {
                    responseDto.IsSuccess=false;
                    responseDto.Message = "NOT FOUND";
                    return Ok(responseDto);
                }

                /*var response = new CouponResponseDto
                {
                    CouponId = mycoupon.CouponId,
                    CouponName = mycoupon.CouponName,
                    DiscountAmount = mycoupon.DiscountAmount,
                    MinAmount = mycoupon.MinAmount
                };*/
                responseDto.Result=_mapper.Map<CouponResponseDto>(mycoupon);
                return Ok(responseDto);    
            }
            catch (Exception ex)
            {
                responseDto.Message = ex.Message;
                responseDto.IsSuccess = false; 
                return Ok(responseDto);
            }
            
        }
        [HttpGet]
        [Route("GetByCode/{code}")]
        public async Task<IActionResult> GetByCode(string  code)
        {
            try
            {
                var data = await coupons.GetCouponsByName(code);
                if(data == null)
                {
                    return NotFound();
                }
                else
                {
                    responseDto.Result = _mapper.Map<CouponResponseDto>(data);
                    return Ok(responseDto);
                }
            }
            catch (Exception ex)
            {
                responseDto.Message = ex.Message;
                responseDto.IsSuccess = false;
                return Ok(responseDto);
            }
        }
        [HttpPost]
        public async Task<IActionResult> createnewCoupon([FromBody] CouponDto coupon)
        {
            try
            {
                var my_data = new Coupon
                {
                    CouponName=coupon.CouponName,
                    DiscountAmount=coupon.DiscountAmount,
                    MinAmount=coupon.MinAmount,
                };
                var data = await coupons.createCoupon(my_data);
                if (data == null)
                {
                    return NotFound();
                }
                responseDto.Result = _mapper.Map<CouponResponseDto>(data);
                responseDto.IsSuccess = true;
                return Ok(responseDto);
            }
            catch (Exception ex)
            {
                responseDto.Message = ex.InnerException?.Message ?? ex.Message;
                responseDto.IsSuccess = false;
                return Ok(responseDto);
            }
        }
        [HttpPut]
        public async Task<IActionResult> update([FromBody] CouponResponseDto dto)
        {
            try
            {
                var my_data = _mapper.Map<Coupon>(dto);
                var data = await coupons.updateCoupon(my_data);
                if (data == null)
                {
                    return NotFound();
                }
                var response = new CouponDto
                {
                    CouponName = dto.CouponName,
                    DiscountAmount = dto.DiscountAmount,
                    MinAmount = dto.MinAmount,
                };
                responseDto.Result = response;
                responseDto.IsSuccess = true;
                responseDto.Message = "Updated succsefully";
                return Ok(responseDto);
            }
            catch (Exception ex)
            {
                responseDto.IsSuccess = false;
                responseDto.Message = ex.InnerException?.Message ?? ex.Message;
                return Ok(responseDto);
            }
        }
        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> delete(int id)
        {
            try
            {
                var data = await coupons.deletecoupon(id);
                if(data == false)
                {
                    return NotFound();
                }
                responseDto.Message = "Deleted succfully";
                responseDto.IsSuccess = true;
                return Ok(responseDto);

            }
            catch(Exception ex)
            {
                responseDto.IsSuccess = false;
                responseDto.Message=ex.Message;
                return Ok(responseDto);
            }
        }
            
    }
}
