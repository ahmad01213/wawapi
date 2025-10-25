using System;
namespace wawapi.ViewModels
{
    public class UserForRegister
    {
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string? ProfileImage { get; set; } // for customer and driver
        public string Password { get; set; }
        public string Role { get; set; }   // customer, driver, store
        public string? DeviceToken { get; set; }
        public string? City { get; set; } // for driver and store         
        public string? SellerLogo { get; set; } // for store only
        public string? DriverVehicle { get; set; } // driver only contains the vehicle details speparated by ,
        public double? Latitude { get; set; } // for driver and store
        public double? Longitude { get; set; } // for driver and store

    }
}

