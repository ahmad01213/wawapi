using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WawApi.ViewModels;
using System.Security.Claims;
using wawapi.Data;

namespace WawApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AddressController : ControllerBase
    {
        private readonly AppDBcontext _context;

        public AddressController(AppDBcontext context)
        {
            _context = context;
        }

        private string GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                throw new UnauthorizedAccessException("User ID not found in token");
            return userIdClaim.Value;
        }

        [HttpPost("add")]
        public async Task<ActionResult<AddressResponse>> AddAddress(AddAddressRequest request)
        {
            var userId = GetUserId();

            // If this is set as default address, unset any existing default address
            if (request.DefaultAddress)
            {
                var existingDefault = await _context.Addresses
                    .FirstOrDefaultAsync(a => a.UserId == userId && a.DefaultAddress);

                if (existingDefault != null)
                {
                    existingDefault.DefaultAddress = false;
                    _context.Addresses.Update(existingDefault);
                }
            }

            var address = new Address
            {
                Name = request.Name,
                UserId = userId,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                DefaultAddress = request.DefaultAddress,
                CreatedAt = DateTime.UtcNow
            };

            _context.Addresses.Add(address);
            await _context.SaveChangesAsync();

            return Ok(new AddressResponse
            {
                Id = address.Id,
                Name = address.Name,
                Latitude = address.Latitude,
                Longitude = address.Longitude,
                DefaultAddress = address.DefaultAddress,
                CreatedAt = address.CreatedAt
            });
        }

        [HttpGet]
        public async Task<ActionResult<List<AddressResponse>>> GetAddresses()
        {
            var userId = GetUserId();
            var addresses = await _context.Addresses
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.DefaultAddress)
                .ThenByDescending(a => a.CreatedAt)
                .Select(a => new AddressResponse
                {
                    Id = a.Id,
                    Name = a.Name,
                    Latitude = a.Latitude,
                    Longitude = a.Longitude,
                    DefaultAddress = a.DefaultAddress,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            return Ok(addresses);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AddressResponse>> GetAddress(int id)
        {
            var userId = GetUserId();
            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

            if (address == null)
                return NotFound("Address not found");

            return Ok(new AddressResponse
            {
                Id = address.Id,
                Name = address.Name,
                Latitude = address.Latitude,
                Longitude = address.Longitude,
                DefaultAddress = address.DefaultAddress,
                CreatedAt = address.CreatedAt
            });
        }

        [HttpPut("update")]
        public async Task<ActionResult<AddressResponse>> UpdateAddress(UpdateAddressRequest request)
        {
            var userId = GetUserId();
            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.Id == request.Id && a.UserId == userId);

            if (address == null)
                return NotFound("Address not found");

            // If this is set as default address, unset any existing default address
            if (request.DefaultAddress)
            {
                var existingDefault = await _context.Addresses
                    .FirstOrDefaultAsync(a => a.UserId == userId && a.DefaultAddress && a.Id != request.Id);

                if (existingDefault != null)
                {
                    existingDefault.DefaultAddress = false;
                    _context.Addresses.Update(existingDefault);
                }
            }

            address.Name = request.Name;
            address.Latitude = request.Latitude;
            address.Longitude = request.Longitude;
            address.DefaultAddress = request.DefaultAddress;

            _context.Addresses.Update(address);
            await _context.SaveChangesAsync();

            return Ok(new AddressResponse
            {
                Id = address.Id,
                Name = address.Name,
                Latitude = address.Latitude,
                Longitude = address.Longitude,
                DefaultAddress = address.DefaultAddress,
                CreatedAt = address.CreatedAt
            });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAddress(int id)
        {
            var userId = GetUserId();
            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

            if (address == null)
                return NotFound("Address not found");

            _context.Addresses.Remove(address);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPut("{id}/set-default")]
        public async Task<ActionResult<AddressResponse>> SetDefaultAddress(int id)
        {
            var userId = GetUserId();
            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

            if (address == null)
                return NotFound("Address not found");

            // Unset any existing default address
            var existingDefault = await _context.Addresses
                .FirstOrDefaultAsync(a => a.UserId == userId && a.DefaultAddress && a.Id != id);

            if (existingDefault != null)
            {
                existingDefault.DefaultAddress = false;
                _context.Addresses.Update(existingDefault);
            }

            address.DefaultAddress = true;
            _context.Addresses.Update(address);
            await _context.SaveChangesAsync();

            return Ok(new AddressResponse
            {
                Id = address.Id,
                Name = address.Name,
                Latitude = address.Latitude,
                Longitude = address.Longitude,
                DefaultAddress = address.DefaultAddress,
                CreatedAt = address.CreatedAt
            });
        }
    }
} 