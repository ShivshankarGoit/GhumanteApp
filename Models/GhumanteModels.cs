using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GhumanteApp.Models
{
    // User Entity
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Nationality { get; set; } = "International";
        public double Latitude { get; set; } = 27.7172; // Default Thamel
        public double Longitude { get; set; } = 85.3240;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    // Login View Model
    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "tourist@ghumante.np";

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = "Password123!";
    }

    // Register View Model
    public class RegisterViewModel
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public string Nationality { get; set; } = "International";
        public double Latitude { get; set; } = 27.7172;
        public double Longitude { get; set; } = 85.3240;
    }

    // Category Entity
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }

    // Place Entity
    public class Place
    {
        [Key]
        public int PlaceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NepaliName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool IsHeritage { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string District { get; set; } = string.Empty;
        public string EntryFeeForeigner { get; set; } = string.Empty;
        public string EntryFeeSAARC { get; set; } = string.Empty;
        public string EntryFeeDomestic { get; set; } = string.Empty;
        public double Rating { get; set; }
        public int ReviewsCount { get; set; }
        public string Image { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public bool IsVerified { get; set; } = true;
        
        // Calculated field for 10 km Spatial Location Query
        public double DistanceKm { get; set; }
    }

    // PlaceDetail Entity
    public class PlaceDetail
    {
        [Key]
        public int DetailId { get; set; }
        public int PlaceId { get; set; }
        public string History { get; set; } = string.Empty;
        public string Importance { get; set; } = string.Empty;
        public string? PastEvents { get; set; }
        public string BestTime { get; set; } = string.Empty;
        public string EtiquetteTips { get; set; } = string.Empty;
    }

    // Hotel Entity
    public class Hotel
    {
        [Key]
        public int HotelId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LocationAddress { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int PricePerNightUSD { get; set; }
        public int PriceNPR { get; set; }
        public double Rating { get; set; }
        public int ReviewsCount { get; set; }
        public int Stars { get; set; } = 4;
        public string Category { get; set; } = string.Empty;
        public string Amenities { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double DistanceKm { get; set; }
    }

    // Hospital Entity
    public class Hospital
    {
        [Key]
        public int HospitalId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string EmergencyHotline { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool Is24Hours { get; set; } = true;
        public string Specialties { get; set; } = string.Empty;
        public double DistanceKm { get; set; }
    }

    // Restaurant Entity
    public class Restaurant
    {
        [Key]
        public int RestaurantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LocationAddress { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string CuisineTypes { get; set; } = string.Empty;
        public string DietaryTypes { get; set; } = string.Empty;
        public string PriceRange { get; set; } = "$$";
        public double Rating { get; set; }
        public int ReviewsCount { get; set; } = 100;
        public string Image { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
    }

    // Ride Entity
    public class Ride
    {
        [Key]
        public int RideId { get; set; }
        public int UserId { get; set; }
        public string PickupLocation { get; set; } = string.Empty;
        public string DropLocation { get; set; } = string.Empty;
        public string VehicleType { get; set; } = "Taxi";
        public int FareNPR { get; set; }
        public string? DriverName { get; set; }
        public string? DriverPhone { get; set; }
        public string? VehicleNumber { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime RequestedAt { get; set; } = DateTime.Now;
    }

    // View Model for 10 km Location Search Page
    public class LocationRadiusSearchViewModel
    {
        public double UserLat { get; set; } = 27.7172; // Default Thamel
        public double UserLng { get; set; } = 85.3240;
        public double RadiusKm { get; set; } = 10.0; // Default 10 KM requirement
        public string CategoryFilter { get; set; } = "all";
        public List<Place> NearbyPlaces { get; set; } = new List<Place>();
        public bool IsLoggedIn { get; set; }
        public string LoggedInUserName { get; set; } = string.Empty;
    }


    // Trip Day Item for Trip Planner
    public class TripDayItem
    {
        public string Type { get; set; } = "destination"; // 'destination' | 'hotel'
        public string Name { get; set; } = string.Empty;
        public int CostNPR { get; set; }
    }

    // Trip Day for Trip Planner
    public class TripDay
    {
        public int DayNum { get; set; }
        public string Title { get; set; } = string.Empty;
        public List<TripDayItem> Items { get; set; } = new List<TripDayItem>();
        public int TotalDayCostNPR => Items.Sum(i => i.CostNPR);
    }

    // Trip Planner View Model
    public class TripPlannerViewModel
    {
        public List<TripDay> Days { get; set; } = new List<TripDay>();
        public List<Place> AvailablePlaces { get; set; } = new List<Place>();
        public int TotalCostNPR => Days.Sum(d => d.TotalDayCostNPR);
    }
}
