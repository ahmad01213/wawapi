namespace wawapi.ViewModels
{
    public class OrderDetailsViewModel
    {
        public wawapi.Models.Order Order { get; set; }

        // Customer
        public string CustomerFullName { get; set; }
        public string CustomerUserName { get; set; }
        public string CustomerPhoneNumber { get; set; }
        public string CustomerProfileImage { get; set; }

        // Store
        public string StoreFullName { get; set; }
        public string StorePhoneNumber { get; set; }
        public string StoreSellerLogo { get; set; }

        // Driver
        public string DriverFullName { get; set; }
        public string DriverUserName { get; set; }
        public string DriverPhoneNumber { get; set; }
        public string DriverProfileImage { get; set; }
    }
} 