using Microsoft.EntityFrameworkCore;
using GhumanteApp.Models;

namespace GhumanteApp.Data
{
    public class GhumanteDbContext : DbContext
    {
        public GhumanteDbContext(DbContextOptions<GhumanteDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Place> Places { get; set; } = null!;
        public DbSet<PlaceDetail> PlaceDetails { get; set; } = null!;
        public DbSet<Hotel> Hotels { get; set; } = null!;
        public DbSet<Restaurant> Restaurants { get; set; } = null!;
        public DbSet<Hospital> Hospitals { get; set; } = null!;
        public DbSet<Ride> Rides { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Entity Relationships
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "heritage", Icon = "fa-landmark" },
                new Category { CategoryId = 2, CategoryName = "nature", Icon = "fa-tree" },
                new Category { CategoryId = 3, CategoryName = "pilgrimage", Icon = "fa-fire" },
                new Category { CategoryId = 4, CategoryName = "adventure", Icon = "fa-mountain" }
            );

            // Seed Default Demo User
            modelBuilder.Entity<User>().HasData(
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
            );

            // Seed Places
            modelBuilder.Entity<Place>().HasData(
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
                    ShortDescription = "Sacred Hindu temple complex dedicated to Lord Shiva on the banks of the Bagmati River.",
                    IsVerified = true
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
                    ShortDescription = "Ancient religious architecture atop a hill overlooking the entire Kathmandu Valley.",
                    IsVerified = true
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
                    ShortDescription = "One of the largest spherical stupas in the world, the heart of Tibetan Buddhism in Nepal.",
                    IsVerified = true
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
                    ShortDescription = "Royal palace complex of Malla and Shah kings featuring wooden carvings and the Living Goddess Kumari.",
                    IsVerified = true
                }
            );

            // Seed Hospitals
            modelBuilder.Entity<Hospital>().HasData(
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
                }
            );
        }
    }
}
