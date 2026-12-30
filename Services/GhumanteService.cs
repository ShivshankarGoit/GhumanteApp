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
            },
            new Place
            {
                PlaceId = 8,
                Name = "Bhaktapur Durbar Square",
                NepaliName = "भक्तपुर दरबार क्षेत्र",
                CategoryId = 1,
                CategoryName = "heritage",
                IsHeritage = true,
                Latitude = 27.6720,
                Longitude = 85.4281,
                District = "Bhaktapur",
                EntryFeeForeigner = "NPR 2,000",
                EntryFeeSAARC = "NPR 500",
                EntryFeeDomestic = "Free",
                Rating = 4.9,
                ReviewsCount = 3100,
                Image = "https://images.unsplash.com/photo-1544735716-392fe2489ffa?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "UNESCO medieval city famous for the 55-Window Palace, Nyatapola Temple, Pottery Square, and Juju Dhau."
            },
            new Place
            {
                PlaceId = 9,
                Name = "Changu Narayan Temple",
                NepaliName = "चाँगुनारायण मन्दिर",
                CategoryId = 3,
                CategoryName = "pilgrimage",
                IsHeritage = true,
                Latitude = 27.7163,
                Longitude = 85.4279,
                District = "Bhaktapur",
                EntryFeeForeigner = "NPR 400",
                EntryFeeSAARC = "NPR 100",
                EntryFeeDomestic = "Free",
                Rating = 4.8,
                ReviewsCount = 780,
                Image = "https://images.unsplash.com/photo-1605640840605-14ac1855827b?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Oldest Hindu temple in the Kathmandu Valley (4th century) perched on a peaceful hilltop ridge."
            },
            new Place
            {
                PlaceId = 10,
                Name = "Garden of Dreams (Swapna Bagaicha)",
                NepaliName = "स्वप्न बगैँचा",
                CategoryId = 2,
                CategoryName = "nature",
                IsHeritage = false,
                Latitude = 27.7142,
                Longitude = 85.3147,
                District = "Thamel, Kathmandu",
                EntryFeeForeigner = "NPR 400",
                EntryFeeSAARC = "NPR 400",
                EntryFeeDomestic = "NPR 150",
                Rating = 4.7,
                ReviewsCount = 1950,
                Image = "https://images.unsplash.com/photo-1585320806297-9794b3e4eeae?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Neo-classical oasis garden built in 1920 with fountains, pavilions, and quiet lawns beside Thamel."
            },
            new Place
            {
                PlaceId = 11,
                Name = "Narayanhiti Palace Museum",
                NepaliName = "नारायणहिटी दरबार संग्रहालय",
                CategoryId = 1,
                CategoryName = "heritage",
                IsHeritage = false,
                Latitude = 27.7157,
                Longitude = 85.3200,
                District = "Durbar Marg, Kathmandu",
                EntryFeeForeigner = "NPR 1,000",
                EntryFeeSAARC = "NPR 500",
                EntryFeeDomestic = "NPR 200",
                Rating = 4.6,
                ReviewsCount = 1420,
                Image = "https://images.unsplash.com/photo-1548013146-72479768bada?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Former royal palace of Nepal's Shah dynasty, now a public museum showcasing royal halls and history."
            },
            new Place
            {
                PlaceId = 12,
                Name = "Budhanilkantha Temple",
                NepaliName = "बूढानीलकण्ठ मन्दिर",
                CategoryId = 3,
                CategoryName = "pilgrimage",
                IsHeritage = false,
                Latitude = 27.7675,
                Longitude = 85.3640,
                District = "Budhanilkantha, Kathmandu",
                EntryFeeForeigner = "Free",
                EntryFeeSAARC = "Free",
                EntryFeeDomestic = "Free",
                Rating = 4.8,
                ReviewsCount = 1680,
                Image = "https://images.unsplash.com/photo-1609766857041-ed402ea8069a?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Sacred open-air shrine featuring a 5-meter stone statue of Lord Vishnu reclining in a cosmic pond."
            },
            new Place
            {
                PlaceId = 13,
                Name = "Kopan Monastery",
                NepaliName = "कोपन गुम्बा",
                CategoryId = 3,
                CategoryName = "pilgrimage",
                IsHeritage = false,
                Latitude = 27.7422,
                Longitude = 85.3639,
                District = "Kapan, Kathmandu",
                EntryFeeForeigner = "Free",
                EntryFeeSAARC = "Free",
                EntryFeeDomestic = "Free",
                Rating = 4.8,
                ReviewsCount = 910,
                Image = "https://images.unsplash.com/photo-1589308078059-be1415eab4c3?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Peaceful Tibetan Buddhist monastery on a hill north of Boudhanath, famous for meditation courses."
            },
            new Place
            {
                PlaceId = 14,
                Name = "Shivapuri Nagarjun National Park",
                NepaliName = "शिवपुरी नागार्जुन राष्ट्रिय निकुञ्ज",
                CategoryId = 4,
                CategoryName = "adventure",
                IsHeritage = false,
                Latitude = 27.8123,
                Longitude = 85.3844,
                District = "Northern Kathmandu",
                EntryFeeForeigner = "NPR 1,000",
                EntryFeeSAARC = "NPR 600",
                EntryFeeDomestic = "NPR 100",
                Rating = 4.7,
                ReviewsCount = 840,
                Image = "https://images.unsplash.com/photo-1501785888041-af3ef285b470?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Lush Himalayan watershed forest offering day hikes to Shivapuri Peak (2,732m) and Baghdwar."
            },
            new Place
            {
                PlaceId = 15,
                Name = "Dakshinkali Temple",
                NepaliName = "दक्षिणकाली मन्दिर",
                CategoryId = 3,
                CategoryName = "pilgrimage",
                IsHeritage = false,
                Latitude = 27.6053,
                Longitude = 85.2635,
                District = "Dakshinkali, Kathmandu",
                EntryFeeForeigner = "Free",
                EntryFeeSAARC = "Free",
                EntryFeeDomestic = "Free",
                Rating = 4.6,
                ReviewsCount = 1120,
                Image = "https://images.unsplash.com/photo-1582650625119-3a31f8fa2699?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Important Hindu shrine dedicated to Goddess Kali nestled in a wooded gorge south of Kathmandu."
            },
            new Place
            {
                PlaceId = 16,
                Name = "Godawari Botanical Garden",
                NepaliName = "गोदावरी बोटानिकल गार्डेन",
                CategoryId = 2,
                CategoryName = "nature",
                IsHeritage = false,
                Latitude = 27.5970,
                Longitude = 85.3793,
                District = "Godawari, Lalitpur",
                EntryFeeForeigner = "NPR 500",
                EntryFeeSAARC = "NPR 200",
                EntryFeeDomestic = "NPR 100",
                Rating = 4.6,
                ReviewsCount = 1350,
                Image = "https://images.unsplash.com/photo-1441974231531-c6227db76b6e?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "National Botanical Garden at the base of Phulchowki hill with orchids, ponds, and picnic lawns."
            },
            new Place
            {
                PlaceId = 17,
                Name = "Phulchowki Hill",
                NepaliName = "फुलचोकी डाँडा",
                CategoryId = 4,
                CategoryName = "adventure",
                IsHeritage = false,
                Latitude = 27.5711,
                Longitude = 85.4046,
                District = "Lalitpur",
                EntryFeeForeigner = "Free",
                EntryFeeSAARC = "Free",
                EntryFeeDomestic = "Free",
                Rating = 4.8,
                ReviewsCount = 670,
                Image = "https://images.unsplash.com/photo-1464822759023-fed622ff2c3b?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Highest hill surrounding Kathmandu Valley (2,762m), famous for rhododendrons, birding, and winter snow."
            },
            new Place
            {
                PlaceId = 18,
                Name = "Phewa Lake (Pokhara)",
                NepaliName = "फेवा ताल (पोखरा)",
                CategoryId = 2,
                CategoryName = "nature",
                IsHeritage = false,
                Latitude = 28.2096,
                Longitude = 83.9595,
                District = "Kaski (Gandaki Province)",
                EntryFeeForeigner = "Free (Boat NPR 500+)",
                EntryFeeSAARC = "Free (Boat NPR 500+)",
                EntryFeeDomestic = "Free (Boat NPR 500+)",
                Rating = 4.9,
                ReviewsCount = 5400,
                Image = "https://images.unsplash.com/photo-1544735716-392fe2489ffa?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Nepal's iconic freshwater lake reflecting Machapuchare (Fishtail) with Tal Barahi island temple."
            },
            new Place
            {
                PlaceId = 19,
                Name = "Sarangkot Viewpoint (Pokhara)",
                NepaliName = "सराङकोट (पोखरा)",
                CategoryId = 2,
                CategoryName = "nature",
                IsHeritage = false,
                Latitude = 28.2417,
                Longitude = 83.9667,
                District = "Kaski (Gandaki Province)",
                EntryFeeForeigner = "NPR 60",
                EntryFeeSAARC = "NPR 60",
                EntryFeeDomestic = "NPR 30",
                Rating = 4.9,
                ReviewsCount = 3800,
                Image = "https://images.unsplash.com/photo-1519681393784-d120267933ba?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "World-famous sunrise viewpoint and paragliding launch overlooking Annapurna and Dhaulagiri."
            },
            new Place
            {
                PlaceId = 20,
                Name = "Lumbini (Maya Devi Temple)",
                NepaliName = "लुम्बिनी (मायादेवी मन्दिर)",
                CategoryId = 3,
                CategoryName = "pilgrimage",
                IsHeritage = true,
                Latitude = 27.4735,
                Longitude = 83.2763,
                District = "Rupandehi (Lumbini Province)",
                EntryFeeForeigner = "NPR 1,000",
                EntryFeeSAARC = "NPR 700 (Indian 80)",
                EntryFeeDomestic = "NPR 20",
                Rating = 4.9,
                ReviewsCount = 4200,
                Image = "https://images.unsplash.com/photo-1589308078059-be1415eab4c3?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "UNESCO World Heritage birthplace of Lord Gautama Buddha, featuring the Sacred Garden and Ashoka Pillar."
            },
            new Place
            {
                PlaceId = 21,
                Name = "Chitwan National Park",
                NepaliName = "चितवन राष्ट्रिय निकुञ्ज",
                CategoryId = 4,
                CategoryName = "adventure",
                IsHeritage = true,
                Latitude = 27.5290,
                Longitude = 84.4239,
                District = "Chitwan (Bagmati Province)",
                EntryFeeForeigner = "NPR 2,000",
                EntryFeeSAARC = "NPR 1,000",
                EntryFeeDomestic = "NPR 150",
                Rating = 4.8,
                ReviewsCount = 3900,
                Image = "https://images.unsplash.com/photo-1501785888041-af3ef285b470?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "UNESCO wildlife sanctuary famous for one-horned rhinos, Bengal tigers, and Rapti River canoe safaris."
            },
            new Place
            {
                PlaceId = 22,
                Name = "Sagarmatha (Everest) National Park",
                NepaliName = "सगरमाथा राष्ट्रिय निकुञ्ज",
                CategoryId = 4,
                CategoryName = "adventure",
                IsHeritage = true,
                Latitude = 27.9381,
                Longitude = 86.6853,
                District = "Solukhumbu (Koshi Province)",
                EntryFeeForeigner = "NPR 3,000",
                EntryFeeSAARC = "NPR 1,500",
                EntryFeeDomestic = "NPR 100",
                Rating = 5.0,
                ReviewsCount = 2900,
                Image = "https://images.unsplash.com/photo-1464822759023-fed622ff2c3b?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Home to Mount Everest (8,848.86m), Namche Bazaar, Tengboche Monastery, and Sherpa heritage."
            },
            new Place
            {
                PlaceId = 23,
                Name = "Janaki Temple (Janakpur)",
                NepaliName = "जानकी मन्दिर (जनकपुर)",
                CategoryId = 3,
                CategoryName = "pilgrimage",
                IsHeritage = false,
                Latitude = 26.7304,
                Longitude = 85.9257,
                District = "Dhanusha (Madhesh Province)",
                EntryFeeForeigner = "Free",
                EntryFeeSAARC = "Free",
                EntryFeeDomestic = "Free",
                Rating = 4.8,
                ReviewsCount = 3400,
                Image = "https://images.unsplash.com/photo-1605640840605-14ac1855827b?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Grand marble palace-temple dedicated to Goddess Sita in Mithila, famous for Vivah Panchami."
            },
            new Place
            {
                PlaceId = 24,
                Name = "Muktinath Temple (Mustang)",
                NepaliName = "मुक्तिनाथ मन्दिर (मुस्ताङ)",
                CategoryId = 3,
                CategoryName = "pilgrimage",
                IsHeritage = false,
                Latitude = 28.8168,
                Longitude = 83.8725,
                District = "Mustang (Gandaki Province)",
                EntryFeeForeigner = "Free (ACAP NPR 3,000)",
                EntryFeeSAARC = "Free (ACAP NPR 1,000)",
                EntryFeeDomestic = "Free",
                Rating = 4.9,
                ReviewsCount = 2600,
                Image = "https://images.unsplash.com/photo-1582650625119-3a31f8fa2699?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "High-altitude sacred temple at 3,800m revered by Hindus and Buddhists with 108 holy water spouts."
            },
            new Place
            {
                PlaceId = 25,
                Name = "Rara Lake (Mugu)",
                NepaliName = "रारा ताल (मुगु)",
                CategoryId = 2,
                CategoryName = "nature",
                IsHeritage = false,
                Latitude = 29.5367,
                Longitude = 82.0733,
                District = "Mugu (Karnali Province)",
                EntryFeeForeigner = "NPR 3,000",
                EntryFeeSAARC = "NPR 1,500",
                EntryFeeDomestic = "NPR 100",
                Rating = 4.9,
                ReviewsCount = 1500,
                Image = "https://images.unsplash.com/photo-1501785888041-af3ef285b470?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Nepal's largest and deepest alpine freshwater lake at 2,990m, surrounded by pine forests."
            },
            new Place
            {
                PlaceId = 26,
                Name = "Bandipur Hill Town",
                NepaliName = "बन्दीपुर",
                CategoryId = 1,
                CategoryName = "heritage",
                IsHeritage = false,
                Latitude = 27.9379,
                Longitude = 84.4070,
                District = "Tanahun (Gandaki Province)",
                EntryFeeForeigner = "Free",
                EntryFeeSAARC = "Free",
                EntryFeeDomestic = "Free",
                Rating = 4.8,
                ReviewsCount = 1750,
                Image = "https://images.unsplash.com/photo-1548013146-72479768bada?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Car-free preserved Newari hilltop bazaar midway between Kathmandu and Pokhara with Himalayan views."
            },
            new Place
            {
                PlaceId = 27,
                Name = "Gorkha Durbar",
                NepaliName = "गोरखा दरबार",
                CategoryId = 1,
                CategoryName = "heritage",
                IsHeritage = false,
                Latitude = 28.0038,
                Longitude = 84.6291,
                District = "Gorkha (Gandaki Province)",
                EntryFeeForeigner = "NPR 200",
                EntryFeeSAARC = "NPR 100",
                EntryFeeDomestic = "NPR 50",
                Rating = 4.7,
                ReviewsCount = 1240,
                Image = "https://images.unsplash.com/photo-1609766857041-ed402ea8069a?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Historic hilltop palace and birthplace of King Prithvi Narayan Shah overlooking Manaslu."
            },
            new Place
            {
                PlaceId = 28,
                Name = "Ilam Tea Gardens (Kanyam)",
                NepaliName = "इलाम चिया बगान",
                CategoryId = 2,
                CategoryName = "nature",
                IsHeritage = false,
                Latitude = 26.9103,
                Longitude = 87.9214,
                District = "Ilam (Koshi Province)",
                EntryFeeForeigner = "Free",
                EntryFeeSAARC = "Free",
                EntryFeeDomestic = "Free",
                Rating = 4.8,
                ReviewsCount = 2100,
                Image = "https://images.unsplash.com/photo-1441974231531-c6227db76b6e?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Rolling emerald tea plantations in eastern Nepal famous for orthodox tea, mist, and sunrise views."
            },
            new Place
            {
                PlaceId = 29,
                Name = "Bardiya National Park",
                NepaliName = "बर्दिया राष्ट्रिय निकुञ्ज",
                CategoryId = 4,
                CategoryName = "adventure",
                IsHeritage = false,
                Latitude = 28.4232,
                Longitude = 81.3800,
                District = "Bardiya (Lumbini Province)",
                EntryFeeForeigner = "NPR 1,500",
                EntryFeeSAARC = "NPR 750",
                EntryFeeDomestic = "NPR 100",
                Rating = 4.9,
                ReviewsCount = 1180,
                Image = "https://images.unsplash.com/photo-1585320806297-9794b3e4eeae?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "Wild, uncrowded Terai national park famous for Royal Bengal tigers, wild elephants, and Karnali river."
            },
            new Place
            {
                PlaceId = 30,
                Name = "Khaptad National Park",
                NepaliName = "खप्तड राष्ट्रिय निकुञ्ज",
                CategoryId = 2,
                CategoryName = "nature",
                IsHeritage = false,
                Latitude = 29.3833,
                Longitude = 81.1667,
                District = "Doti / Bajhang (Sudurpashchim)",
                EntryFeeForeigner = "NPR 3,000",
                EntryFeeSAARC = "NPR 1,500",
                EntryFeeDomestic = "NPR 100",
                Rating = 4.8,
                ReviewsCount = 620,
                Image = "https://images.unsplash.com/photo-1464822759023-fed622ff2c3b?auto=format&fit=crop&w=800&q=80",
                ShortDescription = "High-altitude rolling meadows (patans) in far-west Nepal with Khaptad Baba Ashram and sacred lakes."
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
            },
            new Hotel
            {
                HotelId = 5,
                Name = "Hyatt Regency Kathmandu",
                LocationAddress = "Taragaon, Boudha, Kathmandu",
                Latitude = 27.7219,
                Longitude = 85.3551,
                PricePerNightUSD = 195,
                PriceNPR = 26000,
                Rating = 4.8,
                ReviewsCount = 1150,
                Category = "5-Star Resort",
                Stars = 5,
                Amenities = "37 Acres Garden, Outdoor Pool, Club Oasis Spa, Private Boudha Stupa Access",
                Image = "https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=800&q=80",
                Description = "Luxury Newari-style resort on 37 landscaped acres with direct access to Boudhanath Stupa."
            },
            new Hotel
            {
                HotelId = 6,
                Name = "The Soaltee Kathmandu",
                LocationAddress = "Tahachal, Kathmandu",
                Latitude = 27.6997,
                Longitude = 85.2916,
                PricePerNightUSD = 160,
                PriceNPR = 21300,
                Rating = 4.8,
                ReviewsCount = 1480,
                Category = "5-Star Heritage Luxury",
                Stars = 5,
                Amenities = "12-Acre Gardens, Swimming Pool, Kakori & Bao Xuan Dining, Casino, Spa",
                Image = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?auto=format&fit=crop&w=800&q=80",
                Description = "Iconic 5-star Kathmandu landmark hotel set in tranquil gardens with renowned fine dining."
            },
            new Hotel
            {
                HotelId = 7,
                Name = "Kathmandu Marriott Hotel",
                LocationAddress = "Manakamana Marg, Naxal, Kathmandu",
                Latitude = 27.7115,
                Longitude = 85.3238,
                PricePerNightUSD = 175,
                PriceNPR = 23300,
                Rating = 4.8,
                ReviewsCount = 980,
                Category = "Modern 5-Star",
                Stars = 5,
                Amenities = "Heated Pool, M Club Lounge, Edamame Asian Dining, Spa, Fitness Center",
                Image = "https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=800&q=80",
                Description = "Contemporary 5-star hotel near Durbar Marg and Thamel with Himalayan views and live kitchens."
            },
            new Hotel
            {
                HotelId = 8,
                Name = "Temple Tree Resort & Spa (Pokhara)",
                LocationAddress = "Gaurighat, Lakeside, Pokhara",
                Latitude = 28.2089,
                Longitude = 83.9574,
                PricePerNightUSD = 140,
                PriceNPR = 18700,
                Rating = 4.8,
                ReviewsCount = 870,
                Category = "Lakeside Boutique Resort",
                Stars = 5,
                Amenities = "Pool, Spa, Lake Views, Garden Dining, Free WiFi",
                Image = "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?auto=format&fit=crop&w=800&q=80",
                Description = "Tranquil stone-and-timber boutique resort steps from Phewa Lake in Pokhara."
            },
            new Hotel
            {
                HotelId = 9,
                Name = "Barahi Jungle Lodge (Chitwan)",
                LocationAddress = "Andrauli, West Chitwan",
                Latitude = 27.5620,
                Longitude = 84.1850,
                PricePerNightUSD = 210,
                PriceNPR = 28000,
                Rating = 4.9,
                ReviewsCount = 640,
                Category = "Eco Wildlife Resort",
                Stars = 5,
                Amenities = "Jeep Safari, Riverfront Pool, Naturalist Guides, All Meals",
                Image = "https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=800&q=80",
                Description = "Eco-luxury jungle lodge overlooking the Rapti River with private safari cottages."
            },
            new Hotel
            {
                HotelId = 10,
                Name = "Lumbini Buddha Garden Resort",
                LocationAddress = "Lumbini Sacred Zone, Rupandehi",
                Latitude = 27.4795,
                Longitude = 83.2790,
                PricePerNightUSD = 75,
                PriceNPR = 10000,
                Rating = 4.7,
                ReviewsCount = 410,
                Category = "Peaceful Garden Hotel",
                Stars = 4,
                Amenities = "Meditation Garden, Bicycle Rental, Organic Dining, WiFi",
                Image = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?auto=format&fit=crop&w=800&q=80",
                Description = "Serene resort minutes from Maya Devi Temple, ideal for pilgrims and families."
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
            },
            new Restaurant
            {
                RestaurantId = 6,
                Name = "Fire And Ice Pizzeria",
                LocationAddress = "Tridevi Sadak, Thamel, Kathmandu",
                Latitude = 27.7145,
                Longitude = 85.3137,
                CuisineTypes = "Italian, Pizza",
                DietaryTypes = "Vegetarian Friendly, Vegan Options",
                PriceRange = "$$",
                Rating = 4.7,
                ReviewsCount = 1850,
                Image = "https://images.unsplash.com/photo-1513104890138-7c749659a591?auto=format&fit=crop&w=800&q=80",
                Specialty = "Kathmandu's iconic wood-fired Italian pizzeria and homemade gelato since 1995."
            },
            new Restaurant
            {
                RestaurantId = 7,
                Name = "Roadhouse Cafe Boudha",
                LocationAddress = "Boudhanath Stupa Plaza, Kathmandu",
                Latitude = 27.7213,
                Longitude = 85.3616,
                CuisineTypes = "Italian, Cafe, Continental",
                DietaryTypes = "Vegetarian Friendly, Vegan Options",
                PriceRange = "$$",
                Rating = 4.7,
                ReviewsCount = 920,
                Image = "https://images.unsplash.com/photo-1555396273-367ea4eb4db5?auto=format&fit=crop&w=800&q=80",
                Specialty = "Wood-fired pizzas, pasta, and coffee with panoramic rooftop views of Boudhanath Stupa."
            },
            new Restaurant
            {
                RestaurantId = 8,
                Name = "Rosemary Kitchen & Coffee Shop",
                LocationAddress = "Chaksibari Marg, Thamel, Kathmandu",
                Latitude = 27.7148,
                Longitude = 85.3106,
                CuisineTypes = "Nepali, Continental, Cafe",
                DietaryTypes = "Vegetarian Friendly, Vegan, Gluten-Free Options",
                PriceRange = "$$",
                Rating = 4.8,
                ReviewsCount = 760,
                Image = "https://images.unsplash.com/photo-1517248135467-4c7edcad34c4?auto=format&fit=crop&w=800&q=80",
                Specialty = "Fresh organic Nepali & international dishes, specialty Himalayan coffee, and warm courtyard dining."
            },
            new Restaurant
            {
                RestaurantId = 9,
                Name = "Trisara Thamel",
                LocationAddress = "Lazimpat / Durbar Marg, Kathmandu",
                Latitude = 27.7176,
                Longitude = 85.3189,
                CuisineTypes = "Asian, Continental, Nepali",
                DietaryTypes = "Vegetarian Friendly",
                PriceRange = "$$$",
                Rating = 4.6,
                ReviewsCount = 1100,
                Image = "https://images.unsplash.com/photo-1546069901-ba9599a7e63c?auto=format&fit=crop&w=800&q=80",
                Specialty = "Lively open-air garden courtyard restaurant with live music, wood-fired grills, and Asian fusion."
            },
            new Restaurant
            {
                RestaurantId = 10,
                Name = "Moondance Restaurant (Pokhara)",
                LocationAddress = "Lakeside Road, Pokhara",
                Latitude = 28.2099,
                Longitude = 83.9585,
                CuisineTypes = "Continental, Nepali, Bakery",
                DietaryTypes = "Vegetarian Friendly, Vegan Options",
                PriceRange = "$$",
                Rating = 4.8,
                ReviewsCount = 1320,
                Image = "https://images.unsplash.com/photo-1555396273-367ea4eb4db5?auto=format&fit=crop&w=800&q=80",
                Specialty = "Pokhara's Lakeside favorite for fresh Himalayan trout, wood-fired dishes, and lemon meringue pie."
            },
            new Restaurant
            {
                RestaurantId = 11,
                Name = "KC's Restaurant (Sauraha, Chitwan)",
                LocationAddress = "Sauraha Main Road, Chitwan",
                Latitude = 27.5795,
                Longitude = 84.4960,
                CuisineTypes = "Nepali, Tharu, Continental",
                DietaryTypes = "Vegetarian Friendly",
                PriceRange = "$",
                Rating = 4.6,
                ReviewsCount = 540,
                Image = "https://images.unsplash.com/photo-1567620832903-9fc6debc209f?auto=format&fit=crop&w=800&q=80",
                Specialty = "Authentic Tharu Ghonghi & Dhikri platters, Dal Bhat, and riverside safari snacks."
            },
            new Restaurant
            {
                RestaurantId = 12,
                Name = "Mithila Thali (Janakpur)",
                LocationAddress = "Janaki Chowk, Janakpur",
                Latitude = 26.7315,
                Longitude = 85.9265,
                CuisineTypes = "Maithili, Nepali",
                DietaryTypes = "Pure Vegetarian, Vegan Options",
                PriceRange = "$",
                Rating = 4.8,
                ReviewsCount = 480,
                Image = "https://images.unsplash.com/photo-1546069901-ba9599a7e63c?auto=format&fit=crop&w=800&q=80",
                Specialty = "Traditional Maithili vegetarian thali with Taruwa, Kadhi Bari, and sweet Makhana kheer."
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

        // Admin Helpers
        public List<Hospital> GetAllHospitals() => _hospitals.ToList();
        public List<User> GetAllUsers() => _users.ToList();

        public void AddPlace(Place place)
        {
            place.PlaceId = _places.Count > 0 ? _places.Max(p => p.PlaceId) + 1 : 1;
            if (string.IsNullOrWhiteSpace(place.Image))
                place.Image = "https://images.unsplash.com/photo-1544735716-392fe2489ffa?auto=format&fit=crop&w=800&q=80";
            _places.Add(place);
        }

        public bool DeletePlace(int id)
        {
            var existing = _places.FirstOrDefault(p => p.PlaceId == id);
            if (existing == null) return false;
            _places.Remove(existing);
            return true;
        }

        public void AddHotel(Hotel hotel)
        {
            hotel.HotelId = _hotels.Count > 0 ? _hotels.Max(h => h.HotelId) + 1 : 1;
            if (string.IsNullOrWhiteSpace(hotel.Image))
                hotel.Image = "https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=800&q=80";
            _hotels.Add(hotel);
        }

        public bool DeleteHotel(int id)
        {
            var existing = _hotels.FirstOrDefault(h => h.HotelId == id);
            if (existing == null) return false;
            _hotels.Remove(existing);
            return true;
        }

        public void AddRestaurant(Restaurant restaurant)
        {
            restaurant.RestaurantId = _restaurants.Count > 0 ? _restaurants.Max(r => r.RestaurantId) + 1 : 1;
            if (string.IsNullOrWhiteSpace(restaurant.Image))
                restaurant.Image = "https://images.unsplash.com/photo-1517248135467-4c7edcad34c4?auto=format&fit=crop&w=800&q=80";
            _restaurants.Add(restaurant);
        }

        public bool DeleteRestaurant(int id)
        {
            var existing = _restaurants.FirstOrDefault(r => r.RestaurantId == id);
            if (existing == null) return false;
            _restaurants.Remove(existing);
            return true;
        }

        public void AddHospital(Hospital hospital)
        {
            hospital.HospitalId = _hospitals.Count > 0 ? _hospitals.Max(h => h.HospitalId) + 1 : 1;
            _hospitals.Add(hospital);
        }

        public bool DeleteHospital(int id)
        {
            var existing = _hospitals.FirstOrDefault(h => h.HospitalId == id);
            if (existing == null) return false;
            _hospitals.Remove(existing);
            return true;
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
