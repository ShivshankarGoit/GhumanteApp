IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Categories] (
    [CategoryId] int NOT NULL IDENTITY,
    [CategoryName] nvarchar(max) NOT NULL,
    [Icon] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId])
);

CREATE TABLE [Hospitals] (
    [HospitalId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [EmergencyHotline] nvarchar(max) NOT NULL,
    [Latitude] float NOT NULL,
    [Longitude] float NOT NULL,
    [Is24Hours] bit NOT NULL,
    [Specialties] nvarchar(max) NOT NULL,
    [DistanceKm] float NOT NULL,
    CONSTRAINT [PK_Hospitals] PRIMARY KEY ([HospitalId])
);

CREATE TABLE [Hotels] (
    [HotelId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [LocationAddress] nvarchar(max) NOT NULL,
    [Latitude] float NOT NULL,
    [Longitude] float NOT NULL,
    [PricePerNightUSD] int NOT NULL,
    [PriceNPR] int NOT NULL,
    [Rating] float NOT NULL,
    [ReviewsCount] int NOT NULL,
    [Category] nvarchar(max) NOT NULL,
    [Amenities] nvarchar(max) NOT NULL,
    [Image] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [DistanceKm] float NOT NULL,
    CONSTRAINT [PK_Hotels] PRIMARY KEY ([HotelId])
);

CREATE TABLE [PlaceDetails] (
    [DetailId] int NOT NULL IDENTITY,
    [PlaceId] int NOT NULL,
    [History] nvarchar(max) NOT NULL,
    [Importance] nvarchar(max) NOT NULL,
    [PastEvents] nvarchar(max) NULL,
    [BestTime] nvarchar(max) NOT NULL,
    [EtiquetteTips] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_PlaceDetails] PRIMARY KEY ([DetailId])
);

CREATE TABLE [Places] (
    [PlaceId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [NepaliName] nvarchar(max) NOT NULL,
    [CategoryId] int NOT NULL,
    [CategoryName] nvarchar(max) NOT NULL,
    [IsHeritage] bit NOT NULL,
    [Latitude] float NOT NULL,
    [Longitude] float NOT NULL,
    [District] nvarchar(max) NOT NULL,
    [EntryFeeForeigner] nvarchar(max) NOT NULL,
    [EntryFeeSAARC] nvarchar(max) NOT NULL,
    [EntryFeeDomestic] nvarchar(max) NOT NULL,
    [Rating] float NOT NULL,
    [ReviewsCount] int NOT NULL,
    [Image] nvarchar(max) NOT NULL,
    [ShortDescription] nvarchar(max) NOT NULL,
    [IsVerified] bit NOT NULL,
    [DistanceKm] float NOT NULL,
    CONSTRAINT [PK_Places] PRIMARY KEY ([PlaceId])
);

CREATE TABLE [Restaurants] (
    [RestaurantId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [LocationAddress] nvarchar(max) NOT NULL,
    [Latitude] float NOT NULL,
    [Longitude] float NOT NULL,
    [CuisineTypes] nvarchar(max) NOT NULL,
    [DietaryTypes] nvarchar(max) NOT NULL,
    [PriceRange] nvarchar(max) NOT NULL,
    [Rating] float NOT NULL,
    [Image] nvarchar(max) NOT NULL,
    [Specialty] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Restaurants] PRIMARY KEY ([RestaurantId])
);

CREATE TABLE [Rides] (
    [RideId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [PickupLocation] nvarchar(max) NOT NULL,
    [DropLocation] nvarchar(max) NOT NULL,
    [VehicleType] nvarchar(max) NOT NULL,
    [FareNPR] int NOT NULL,
    [DriverName] nvarchar(max) NULL,
    [DriverPhone] nvarchar(max) NULL,
    [VehicleNumber] nvarchar(max) NULL,
    [Status] nvarchar(max) NOT NULL,
    [RequestedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Rides] PRIMARY KEY ([RideId])
);

CREATE TABLE [Users] (
    [UserId] int NOT NULL IDENTITY,
    [FullName] nvarchar(max) NOT NULL,
    [Email] nvarchar(450) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Nationality] nvarchar(max) NOT NULL,
    [Latitude] float NOT NULL,
    [Longitude] float NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId])
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Icon') AND [object_id] = OBJECT_ID(N'[Categories]'))
    SET IDENTITY_INSERT [Categories] ON;
INSERT INTO [Categories] ([CategoryId], [CategoryName], [Icon])
VALUES (1, N'heritage', N'fa-landmark'),
(2, N'nature', N'fa-tree'),
(3, N'pilgrimage', N'fa-fire'),
(4, N'adventure', N'fa-mountain');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Icon') AND [object_id] = OBJECT_ID(N'[Categories]'))
    SET IDENTITY_INSERT [Categories] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'HospitalId', N'Address', N'DistanceKm', N'EmergencyHotline', N'Is24Hours', N'Latitude', N'Longitude', N'Name', N'Phone', N'Specialties') AND [object_id] = OBJECT_ID(N'[Hospitals]'))
    SET IDENTITY_INSERT [Hospitals] ON;
INSERT INTO [Hospitals] ([HospitalId], [Address], [DistanceKm], [EmergencyHotline], [Is24Hours], [Latitude], [Longitude], [Name], [Phone], [Specialties])
VALUES (1, N'Thapathali, Kathmandu', 0.0E0, N'102 / +977-1-4258554', CAST(1 AS bit), 27.689399999999999E0, 85.318600000000004E0, N'Norvic International Hospital', N'+977-1-5970032', N'Trauma & Emergency Care, Cardiology, ICU, Tourist Cell'),
(2, N'Lazimpat, Kathmandu', 0.0E0, N'+977-1-4435232', CAST(1 AS bit), 27.723099999999999E0, 85.317400000000006E0, N'CIWEC Hospital & Travel Medicine Center', N'+977-1-4424111', N'Altitude Sickness, Trekking Medicine, Diarrhea Care');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'HospitalId', N'Address', N'DistanceKm', N'EmergencyHotline', N'Is24Hours', N'Latitude', N'Longitude', N'Name', N'Phone', N'Specialties') AND [object_id] = OBJECT_ID(N'[Hospitals]'))
    SET IDENTITY_INSERT [Hospitals] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PlaceId', N'CategoryId', N'CategoryName', N'DistanceKm', N'District', N'EntryFeeDomestic', N'EntryFeeForeigner', N'EntryFeeSAARC', N'Image', N'IsHeritage', N'IsVerified', N'Latitude', N'Longitude', N'Name', N'NepaliName', N'Rating', N'ReviewsCount', N'ShortDescription') AND [object_id] = OBJECT_ID(N'[Places]'))
    SET IDENTITY_INSERT [Places] ON;
INSERT INTO [Places] ([PlaceId], [CategoryId], [CategoryName], [DistanceKm], [District], [EntryFeeDomestic], [EntryFeeForeigner], [EntryFeeSAARC], [Image], [IsHeritage], [IsVerified], [Latitude], [Longitude], [Name], [NepaliName], [Rating], [ReviewsCount], [ShortDescription])
VALUES (1, 3, N'pilgrimage', 0.0E0, N'Kathmandu', N'Free', N'NPR 1,000', N'NPR 100', N'https://images.unsplash.com/photo-1544735716-392fe2489ffa?auto=format&fit=crop&w=800&q=80', CAST(1 AS bit), CAST(1 AS bit), 27.7104E0, 85.348699999999994E0, N'Pashupatinath Temple', N'पशुपतिनाथ मन्दिर', 4.9000000000000004E0, 1240, N'Sacred Hindu temple complex dedicated to Lord Shiva on the banks of the Bagmati River.'),
(2, 1, N'heritage', 0.0E0, N'Kathmandu Hilltop', N'Free', N'NPR 200', N'NPR 50', N'https://images.unsplash.com/photo-1584551246679-0daf3d275d0f?auto=format&fit=crop&w=800&q=80', CAST(1 AS bit), CAST(1 AS bit), 27.7149E0, 85.290300000000002E0, N'Swayambhunath (Monkey Temple)', N'स्वयम्भूनाथ', 4.7999999999999998E0, 980, N'Ancient religious architecture atop a hill overlooking the entire Kathmandu Valley.'),
(3, 1, N'heritage', 0.0E0, N'Boudha, Kathmandu', N'Free', N'NPR 400', N'NPR 100', N'https://images.unsplash.com/photo-1605640840605-14ac1855827b?auto=format&fit=crop&w=800&q=80', CAST(1 AS bit), CAST(1 AS bit), 27.721499999999999E0, 85.361999999999995E0, N'Boudhanath Stupa', N'बौद्धनाथ', 4.9000000000000004E0, 1450, N'One of the largest spherical stupas in the world, the heart of Tibetan Buddhism in Nepal.'),
(4, 1, N'heritage', 0.0E0, N'Old Kathmandu', N'Free', N'NPR 1,000', N'NPR 150', N'https://images.unsplash.com/photo-1579621970563-ebec7560ff3e?auto=format&fit=crop&w=800&q=80', CAST(1 AS bit), CAST(1 AS bit), 27.7042E0, 85.307199999999995E0, N'Kathmandu Durbar Square', N'काठमाडौँ दरबार क्षेत्र', 4.7000000000000002E0, 890, N'Royal palace complex of Malla and Shah kings featuring wooden carvings and the Living Goddess Kumari.');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PlaceId', N'CategoryId', N'CategoryName', N'DistanceKm', N'District', N'EntryFeeDomestic', N'EntryFeeForeigner', N'EntryFeeSAARC', N'Image', N'IsHeritage', N'IsVerified', N'Latitude', N'Longitude', N'Name', N'NepaliName', N'Rating', N'ReviewsCount', N'ShortDescription') AND [object_id] = OBJECT_ID(N'[Places]'))
    SET IDENTITY_INSERT [Places] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'CreatedAt', N'Email', N'FullName', N'Latitude', N'Longitude', N'Nationality', N'PasswordHash') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] ON;
INSERT INTO [Users] ([UserId], [CreatedAt], [Email], [FullName], [Latitude], [Longitude], [Nationality], [PasswordHash])
VALUES (1, '2026-09-16T13:22:05.7480236+05:45', N'tourist@ghumante.np', N'John Doe', 27.717199999999998E0, 85.323999999999998E0, N'International', N'Password123!');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'CreatedAt', N'Email', N'FullName', N'Latitude', N'Longitude', N'Nationality', N'PasswordHash') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] OFF;

CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260916073707_InitialCreate', N'10.0.12');

COMMIT;
GO

