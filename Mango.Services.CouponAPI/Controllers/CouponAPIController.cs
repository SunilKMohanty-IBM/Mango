using AutoMapper;
using Mango.Services.CouponAPI.Data;
using Mango.Services.CouponAPI.Models;
using Mango.Services.CouponAPI.Models.Dto;
using Mango.Services.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mango.Services.CouponAPI.Controllers
{
    [Route("api/coupons")]
    [ApiController]
    //[Authorize]
    [Authorize(Roles = "ADMIN")]
    public class CouponAPIController : ControllerBase
    {
        private readonly AppDbContext _db;
        private ResponseDto _response;
        private IMapper _mapper;

       public CouponAPIController(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
            _response = new ResponseDto();
        }

        // GET: api/Coupon
        [HttpGet]
        public async Task<ActionResult<ResponseDto>> GetCoupons()
        {
            try
            {
                IEnumerable<Coupon> coupons = await _db.Coupons.ToListAsync();
                _response.Result = _mapper.Map<IEnumerable<CouponDto>>(coupons);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            if(!_response.IsSuccess) return BadRequest(_response);
            return Ok(_response);
        }

        //[HttpGet("{id}")]
        [HttpGet]
        [Route("{id:int}")]
        public async Task<ActionResult<ResponseDto>> GetCouponById(int id)
        {
            try
            {
                var coupon = await _db.Coupons.FindAsync(id);
                
                if (coupon == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = $"Coupon with id {id} not found.";
                    return NotFound(_response);
                }

                _response.Result = _mapper.Map<CouponDto>(coupon);

            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            if(!_response.IsSuccess) return BadRequest(_response);
            return Ok(_response);
        }

        [HttpGet]
        [Route("GetByCode/{code}")]
        [AllowAnonymous]
        public async Task<ActionResult<ResponseDto>> GetByCode(string code)
        {
            try
            {
                var coupon = await _db.Coupons.FirstOrDefaultAsync(u => u.CouponCode.ToLower() == code.ToLower());

                if (coupon == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = $"Coupon with code {code} not found.";
                    return NotFound(_response);
                }

                _response.Result = _mapper.Map<CouponDto>(coupon);

            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            if(!_response.IsSuccess) return BadRequest(_response);
            return Ok(_response);
        }

        // POST: api/Coupon
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<ResponseDto>> CreateCoupon([FromBody] CouponDto couponDto)
        {
            try
            {
                if (couponDto.CouponId > 0)
                {
                    _response.IsSuccess = false;
                    _response.Message = "CouponId must be empty for creating a new coupon.";
                    return BadRequest(_response);
                }

                var coupon = _mapper.Map<Coupon>(couponDto);
                _db.Coupons.Add(coupon);
                await _db.SaveChangesAsync();
                _response.Result = _mapper.Map<CouponDto>(coupon);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            if (!_response.IsSuccess) return BadRequest(_response);
            return Ok(_response);
        }

        // PUT: api/Coupon/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<ResponseDto>> UpdateCoupon([FromBody] CouponDto couponDto)
        {
            try
            {
                if(couponDto.CouponId == 0)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Coupon Id is required.";
                    return BadRequest(_response);
                }

                if(!CouponExists(couponDto.CouponId))
                {
                    _response.IsSuccess = false;
                    _response.Message = $"Coupon with id {couponDto.CouponId} not found.";
                    return NotFound(_response);
                }

                var coupon = _mapper.Map<Coupon>(couponDto);
                _db.Coupons.Update(coupon);
                await _db.SaveChangesAsync();
                _response.Result = _mapper.Map<CouponDto>(coupon);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            if (!_response.IsSuccess) return BadRequest(_response);
            return Ok(_response);            
        }        

        // DELETE: api/Coupon/5
        [HttpDelete("{id}")]
        //[HttpDelete]
        //[Route("{id:int}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<ResponseDto>> DeleteCoupon(int? id)
        {
            try
            {
                var coupon = await _db.Coupons.FindAsync(id);

                if(coupon == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = $"Coupon with id {id} not found.";
                    return NotFound(_response);
                }

                _db.Coupons.Remove(coupon);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            if (!_response.IsSuccess) return BadRequest(_response);
            return Ok(_response);
        }

        private bool CouponExists(int? id)
        {
            return _db.Coupons.Any(e => e.CouponId == id);
        }
    }
}

