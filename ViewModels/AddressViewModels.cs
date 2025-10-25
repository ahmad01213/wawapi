using System;

namespace WawApi.ViewModels
{
    public class AddAddressRequest
    {
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool DefaultAddress { get; set; }
    }

    public class UpdateAddressRequest
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool DefaultAddress { get; set; }
    }

    public class AddressResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool DefaultAddress { get; set; }
        public DateTime CreatedAt { get; set; }
    }
} 