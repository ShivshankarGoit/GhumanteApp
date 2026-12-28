using System;
using System.Collections.Generic;
using System.Linq;
using GhumanteApp.Models;

namespace GhumanteApp.Services
{
    public class GhumanteService
    {
        private static readonly List<User> _users = new List<User>
        {
            new User
            {
                UserId = 1,
                FullName = "John Doe",
                Email = "tourist@ghumante.np",
                PasswordHash = "Password123!",
                Nationality = "International",
                Latitude = 27.7172,
                Longitude = 85.3240
            }
        };

        private static readonly List<Place> _places = new List<Place>
        {
            new Place
            {
                PlaceId = 1,
                Name = "Pashupatinath Temple",
                NepaliName = "पशुपतिनाथ मन्दिर",
                CategoryId = 3,
                CategoryName = "pilgrimage",
                IsHeritage = true,
                Latitude = 27.7104,
                Longitude = 85.3487,
                District = "Kathmandu",
                EntryFeeForeigner = "NPR 1,000",
                EntryFeeSAARC = "NPR 100",
                EntryFeeDomestic = "Free",
                Rating = 4.9,
                ReviewsCount = 1240,
                Image = "https://images.unsplash.com/photo-1544735716-392fe2489ffa?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Sacred Hindu temple complex dedicated to Lord Shiva on the banks of the Bagmati River."
            },
            new Place
            {
                PlaceId = 2,
                Name = "Swayambhunath (Monkey Temple)",
                NepaliName = "स्वयम्भूनाथ",
                CategoryId = 1,
                CategoryName = "heritage",
                IsHeritage = true,
                Latitude = 27.7149,
                Longitude = 85.2903,
                District = "Kathmandu Hilltop",
                EntryFeeForeigner = "NPR 200",
                EntryFeeSAARC = "NPR 50",
                EntryFeeDomestic = "Free",
                Rating = 4.8,
                ReviewsCount = 980,
                Image = "https://images.unsplash.com/photo-1584551246679-0daf3d275d0f?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Ancient religious architecture atop a hill overlooking the entire Kathmandu Valley."
            },
            new Place
            {
                PlaceId = 3,
                Name = "Boudhanath Stupa",
                NepaliName = "बौद्धनाथ",
                CategoryId = 1,
                CategoryName = "heritage",
                IsHeritage = true,
                Latitude = 27.7215,
                Longitude = 85.3620,
                District = "Boudha, Kathmandu",
                EntryFeeForeigner = "NPR 400",
                EntryFeeSAARC = "NPR 100",
                EntryFeeDomestic = "Free",
                Rating = 4.9,
                ReviewsCount = 1450,
                Image = "https://images.unsplash.com/photo-1605640840605-14ac1855827b?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "One of the largest spherical stupas in the world, the heart of Tibetan Buddhism in Nepal."
            },
            new Place
            {
                PlaceId = 4,
                Name = "Kathmandu Durbar Square",
                NepaliName = "काठमाडौँ दरबार क्षेत्र",
                CategoryId = 1,
                CategoryName = "heritage",
                IsHeritage = true,
                Latitude = 27.7042,
                Longitude = 85.3072,
                District = "Old Kathmandu",
                EntryFeeForeigner = "NPR 1,000",
                EntryFeeSAARC = "NPR 150",
                EntryFeeDomestic = "Free",
                Rating = 4.7,
                ReviewsCount = 890,
                Image = "https://images.unsplash.com/photo-1579621970563-ebec7560ff3e?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Royal palace complex of Malla and Shah kings featuring wooden carvings and the Living Goddess Kumari."
            },
            new Place
            {
                PlaceId = 5,
                Name = "Patan Durbar Square",
                NepaliName = "पाटन दरबार क्षेत्र",
                CategoryId = 1,
                CategoryName = "heritage",
                IsHeritage = true,
                Latitude = 27.6744,
                Longitude = 85.3252,
                District = "Lalitpur",
                EntryFeeForeigner = "NPR 1,000",
                EntryFeeSAARC = "NPR 250",
                EntryFeeDomestic = "Free",
                Rating = 4.9,
                ReviewsCount = 1100,
                Image = "https://images.unsplash.com/photo-1540555700478-4be289fbecef?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Masterpiece of Newari architecture, stone Krishna temple, and traditional metalcraft."
            },
            new Place
            {
                PlaceId = 6,
                Name = "Nagarkot Sunrise Viewpoint",
                NepaliName = "नगरकोट",
                CategoryId = 2,
                CategoryName = "nature",
                IsHeritage = false,
                Latitude = 27.7174,
                Longitude = 85.5204,
                District = "Bhaktapur Hills (32km)",
                EntryFeeForeigner = "NPR 339",
                EntryFeeSAARC = "NPR 339",
                EntryFeeDomestic = "Free",
                Rating = 4.8,
                ReviewsCount = 750,
                Image = "https://images.unsplash.com/photo-1506744038136-46273834b3fb?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Hill station famed for panoramic views of 8 Himalayan ranges including Mt. Everest."
            },
            new Place
            {
                PlaceId = 7,
                Name = "Chandragiri Hills",
                NepaliName = "चन्द्रागिरी डाँडा",
                CategoryId = 4,
                CategoryName = "adventure",
                IsHeritage = false,
                Latitude = 27.6711,
                Longitude = 85.2078,
                District = "South-West Kathmandu",
                EntryFeeForeigner = "USD 22",
                EntryFeeSAARC = "NPR 1,200",
                EntryFeeDomestic = "NPR 790",
                Rating = 4.7,
                ReviewsCount = 920,
                Image = "https://images.unsplash.com/photo-1519681393784-d120267933ba?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Scenic cable car ride up to 2,551m summit offering 360-degree Himalayan views."
            }
        };

        private static readonly List<Hospital> _hospitals = new List<Hospital>
        {
            new Hospital
            {
                HospitalId = 1,
                Name = "Norvic International Hospital",
                Address = "Thapathali, Kathmandu",
                Phone = "+977-1-5970032",
                EmergencyHotline = "102 / +977-1-4258554",
                Latitude = 27.6894,
                Longitude = 85.3186,
                Is24Hours = true,
                Specialties = "Trauma & Emergency Care, Cardiology, ICU, Tourist Cell"
            },
            new Hospital
            {
                HospitalId = 2,
                Name = "CIWEC Hospital & Travel Medicine Center",
                Address = "Lazimpat, Kathmandu",
                Phone = "+977-1-4424111",
                EmergencyHotline = "+977-1-4435232",
                Latitude = 27.7231,
                Longitude = 85.3174,
                Is24Hours = true,
                Specialties = "Altitude Sickness, Trekking Medicine, Diarrhea Care"
            },
            new Hospital
            {
                HospitalId = 3,
                Name = "Grande International Hospital",
                Address = "Dhapasi, Tokha, Kathmandu",
                Phone = "+977-1-5184888",
                EmergencyHotline = "+977-9801202550",
                Latitude = 27.7548,
                Longitude = 85.3271,
                Is24Hours = true,
                Specialties = "Helicopter Evacuation Pad, Surgical Care, Orthopedics"
            },
            new Hospital
            {
                HospitalId = 4,
                Name = "Bir Hospital (National Trauma Center)",
                Address = "Kanti Path, Sundhara, Kathmandu",
                Phone = "+977-1-4221988",
                EmergencyHotline = "102 / +977-1-4221119",
                Latitude = 27.7048,
                Longitude = 85.3135,
                Is24Hours = true,
                Specialties = "National Central Emergency Unit, Trauma Surgery, Burn Unit"
            },
            new Hospital
            {
                HospitalId = 5,
                Name = "Tribhuvan University Teaching Hospital (TUTH)",
                Address = "Maharajgunj, Kathmandu",
                Phone = "+977-1-4412404",
                EmergencyHotline = "+977-1-4412505",
                Latitude = 27.7362,
                Longitude = 85.3308,
                Is24Hours = true,
                Specialties = "Level 1 Public Emergency, Trauma Center, Affordable Care"
            }
        };

        private static readonly List<Hotel> _hotels = new List<Hotel>
        {
            new Hotel
            {
                HotelId = 1,
                Name = "Dwarika's Hotel Kathmandu",
                LocationAddress = "Battisputali, Kathmandu",
                Latitude = 27.7028,
                Longitude = 85.3421,
                PricePerNightUSD = 280,
                PriceNPR = 37500,
                Rating = 4.9,
                ReviewsCount = 430,
                Category = "Luxury Heritage",
                Stars = 5,
                Amenities = "Pool, Spa, Fine Dining, Free WiFi, Heritage Architecture, Airport Shuttle",
                Image = "https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=800&q=80",
                Description = "Living museum resort featuring preserved 14th-century woodcarvings, tranquil courtyards, and organic Nepalese dining."
            },
            new Hotel
            {
                HotelId = 2,
                Name = "Aloft Kathmandu Thamel",
                LocationAddress = "Chhaya Center, Thamel, Kathmandu",
                Latitude = 27.7153,
                Longitude = 85.3123,
                PricePerNightUSD = 120,
                PriceNPR = 16000,
                Rating = 4.7,
                ReviewsCount = 620,
                Category = "Modern Business",
                Stars = 5,
                Amenities = "Indoor Pool, Rooftop Lounge, Fitness Center, Free High-speed WiFi, Bar",
                Image = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?auto=format&fit=crop&w=800&q=80",
                Description = "Vibrant modern hotel in the heart of Thamel tourist district with rooftop city panorama."
            },
            new Hotel
            {
                HotelId = 3,
                Name = "Hotel Mulberry",
                LocationAddress = "Jyatha, Thamel, Kathmandu",
                Latitude = 27.7121,
                Longitude = 85.3142,
                PricePerNightUSD = 85,
                PriceNPR = 11300,
                Rating = 4.6,
                ReviewsCount = 310,
                Category = "Boutique",
                Stars = 4,
                Amenities = "Rooftop Infinity Pool, Cocoon Spa, Buffet Breakfast, Airport Transfer",
                Image = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?auto=format&fit=crop&w=800&q=80",
                Description = "Full-service boutique hotel featuring Kathmandu's first rooftop infinity pool overlooking Swayambhunath."
            },
            new Hotel
            {
                HotelId = 4,
                Name = "Traditional Comfort Boutique Hotel",
                LocationAddress = "Kamal Pokhari, Kathmandu",
                Latitude = 27.7109,
                Longitude = 85.3245,
                PricePerNightUSD = 65,
                PriceNPR = 8700,
                Rating = 4.8,
                ReviewsCount = 240,
                Category = "Cultural Homestay Style",
                Stars = 4,
                Amenities = "Brickwork Design, Rooftop Terrace, Organic Cafe, Free WiFi, Quiet Neighborhood",
                Image = "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?auto=format&fit=crop&w=800&q=80",
                Description = "Handcrafted Newari brickwork and carved wood design combining authentic artistry with modern comfort."
            }
        };

        private static readonly List<Restaurant> _restaurants = new List<Restaurant>
        {
            new Restaurant
            {
                RestaurantId = 1,
                Name = "Bhojan Griha",
                LocationAddress = "Dillibazar, Kathmandu",
                Latitude = 27.7056,
                Longitude = 85.3267,
                CuisineTypes = "Nepali, Newari",
                DietaryTypes = "Vegetarian Friendly, Vegan Options",
                PriceRange = "$$$",
                Rating = 4.8,
                ReviewsCount = 510,
                Image = "https://images.unsplash.com/photo-1555396273-367ea4eb4db5?auto=format&fit=crop&w=800&q=80",
                Specialty = "Authentic 5-course Newari Feast & Live Cultural Folk Dance Performance in a 150-year-old mansion."
            },
            new Restaurant
            {
                RestaurantId = 2,
                Name = "OR2K Thamel",
                LocationAddress = "Mandala Street, Thamel, Kathmandu",
                Latitude = 27.7142,
                Longitude = 85.3115,
                CuisineTypes = "Middle Eastern, Continental",
                DietaryTypes = "Pure Vegetarian, Vegan, Halal Friendly",
                PriceRange = "$$",
                Rating = 4.7,
                ReviewsCount = 890,
                Image = "https://images.unsplash.com/photo-1517248135467-4c7edcad34c4?auto=format&fit=crop&w=800&q=80",
                Specialty = "Floor cushion seating, vibrant organic vegetarian food, legendary Shakshuka and Falafel platters."
            },
            new Restaurant
            {
                RestaurantId = 3,
                Name = "Mustang Thakali Chhweyang",
                LocationAddress = "Thamel & Jhamsikhel, Kathmandu",
                Latitude = 27.7158,
                Longitude = 85.3102,
                CuisineTypes = "Thakali, Nepali",
                DietaryTypes = "Vegetarian Friendly, Gluten-Free Options",
                PriceRange = "$$",
                Rating = 4.9,
                ReviewsCount = 740,
                Image = "https://images.unsplash.com/photo-1546069901-ba9599a7e63c?auto=format&fit=crop&w=800&q=80",
                Specialty = "Authentic Himalayan Thakali Khana Set with buckwheat dhido, Jimbu-seasoned lentil soup, and yak butter ghee."
            },
            new Restaurant
            {
                RestaurantId = 4,
                Name = "Yangling Tibetan Restaurant",
                LocationAddress = "Kaldhara, Thamel, Kathmandu",
                Latitude = 27.7169,
                Longitude = 85.3089,
                CuisineTypes = "Tibetan, Momo",
                DietaryTypes = "Vegetarian Options",
                PriceRange = "$",
                Rating = 4.8,
                ReviewsCount = 1200,
                Image = "https://images.unsplash.com/photo-1496116218417-1a781b1c416c?auto=format&fit=crop&w=800&q=80",
                Specialty = "Handmade juicy Steamed & Chilli Momos, Thukpa noodles, and Tibetan Thenthuk soup."
            },
            new Restaurant
            {
                RestaurantId = 5,
                Name = "Newa Lahana Kirtipur",
                LocationAddress = "Kirtipur Old Town, Kathmandu",
                Latitude = 27.6789,
                Longitude = 85.2764,
                CuisineTypes = "Newari",
                DietaryTypes = "Vegetarian Options",
                PriceRange = "$",
                Rating = 4.8,
                ReviewsCount = 630,
                Image = "https://images.unsplash.com/photo-1567620832903-9fc6debc209f?auto=format&fit=crop&w=800&q=80",
                Specialty = "Community-run authentic Newari eatery. Choila, Samay Baji set, Bara (lentil patties), and fresh Aila."
            }
        };

        // Calculate Haversine Ground Distance in Kilometers
        public static double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2)
        {
            var r = 6371; // Earth radius in km
            var dLat = (lat2 - lat1) * Math.PI / 180.0;
            var dLon = (lon2 - lon1) * Math.PI / 180.0;
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return Math.Round(r * c, 2);
        }

        // T-SQL Spatial Stored Procedure Simulation: Get Places Within Specified Radius (e.g., 10 km)
        public List<Place> GetPlacesWithinRadius(double userLat, double userLng, double radiusKm = 10.0, string categoryFilter = "all")
        {
            var results = new List<Place>();

            foreach (var place in _places)
            {
                if (categoryFilter != "all" && !place.CategoryName.Equals(categoryFilter, StringComparison.OrdinalIgnoreCase))
                    continue;

                double dist = CalculateDistanceKm(userLat, userLng, place.Latitude, place.Longitude);
                if (dist <= radiusKm)
                {
                    place.DistanceKm = dist;
                    results.Add(place);
                }
            }

            return results.OrderBy(p => p.DistanceKm).ToList();
        }

        // Get Hospitals within Radius
        public List<Hospital> GetHospitalsNearby(double userLat, double userLng)
        {
            foreach (var hosp in _hospitals)
            {
                hosp.DistanceKm = CalculateDistanceKm(userLat, userLng, hosp.Latitude, hosp.Longitude);
            }
            return _hospitals.OrderBy(h => h.DistanceKm).ToList();
        }

        // Authentication Methods
        public User? Authenticate(string email, string password)
        {
            return _users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && u.PasswordHash == password);
        }

        public User Register(string fullName, string email, string password, string nationality)
        {
            var newUser = new User
            {
                UserId = _users.Count + 1,
                FullName = fullName,
                Email = email,
                PasswordHash = password,
                Nationality = nationality,
                Latitude = 27.7172,
                Longitude = 85.3240
            };
            _users.Add(newUser);
            return newUser;
        }

        public Place? GetPlaceById(int id)
        {
            return _places.FirstOrDefault(p => p.PlaceId == id);
        }

        // Hotel Methods
        public List<Hotel> GetAllHotels()
        {
            return _hotels.OrderByDescending(h => h.Rating).ToList();
        }

        public Hotel? GetHotelById(int id)
        {
            return _hotels.FirstOrDefault(h => h.HotelId == id);
        }

        // Restaurant Methods
        public List<Restaurant> GetAllRestaurants()
        {
            return _restaurants.OrderByDescending(r => r.Rating).ToList();
        }

        public List<Restaurant> GetNearbyRestaurants(double userLat, double userLng, string cuisineFilter = "all")
        {
            var results = new List<Restaurant>();
            foreach (var rest in _restaurants)
            {
                double dist = CalculateDistanceKm(userLat, userLng, rest.Latitude, rest.Longitude);
                if (cuisineFilter != "all" && !rest.CuisineTypes.Contains(cuisineFilter, StringComparison.OrdinalIgnoreCase))
                    continue;
                results.Add(rest);
            }
            return results.OrderByDescending(r => r.Rating).ToList();
        }

        // Trip Planner
        public TripPlannerViewModel GetTripPlannerData()
        {
            return new TripPlannerViewModel
            {
                Days = new List<TripDay>
                {
                    new TripDay
                    {
                        DayNum = 1,
                        Title = "UNESCO Heritage & Ancient Palaces",
                        Items = new List<TripDayItem>
                        {
                            new TripDayItem { Type = "destination", Name = "Pashupatinath Temple", CostNPR = 1000 },
                            new TripDayItem { Type = "destination", Name = "Boudhanath Stupa", CostNPR = 400 },
                            new TripDayItem { Type = "hotel", Name = "Dwarika's Hotel Kathmandu", CostNPR = 37500 }
                        }
                    },
                    new TripDay
                    {
                        DayNum = 2,
                        Title = "Monkey Temple & Himalayan Sunrise",
                        Items = new List<TripDayItem>
                        {
                            new TripDayItem { Type = "destination", Name = "Swayambhunath (Monkey Temple)", CostNPR = 200 },
                            new TripDayItem { Type = "destination", Name = "Nagarkot Sunrise Viewpoint", CostNPR = 339 },
                            new TripDayItem { Type = "hotel", Name = "Aloft Kathmandu Thamel", CostNPR = 16000 }
                        }
                    }
                },
                AvailablePlaces = _places.ToList()
            };
        }

        // Get all places for trip planner
        public List<Place> GetAllPlaces()
        {
            return _places.ToList();
        }
    }
}
