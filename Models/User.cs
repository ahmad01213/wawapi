using System;
using Microsoft.AspNetCore.Identity;

namespace wawapi.Models
{
    public class User : IdentityUser
    {
        public string Role { get; set; }
        public string FullName { get; set; }
        public string? DeviceToken { get; set; }
        public string Status { get; set; } = "Pending";
        public string? Code { get; set; }
        public string? City { get; set; }
        public string? SellerLogo { get; set; }
        public string? DriverVehicle { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public string? ProfileImage { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
     
    }
}

