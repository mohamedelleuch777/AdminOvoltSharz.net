using AdminPanel.Models;
using AdminPanel.Services;
using AdminPanel.Constants;

namespace AdminPanel.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AdminPanelDbContext context, IServiceProvider serviceProvider)
    {
        // Ensure database is created
        context.Database.EnsureCreated();

        // Seed admin user if not exists
        if (!context.Users.Any())
        {
            var authService = serviceProvider.GetRequiredService<IAuthService>();
            
            var adminUser = new User
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Super Admin",
                Email = "admin@ovolt.com",
                PasswordHash = await authService.HashPasswordAsync("admin123"),
                Role = ApplicationConstants.Roles.SuperAdmin,
                BrandAccess = new List<string> { ApplicationConstants.Brands.Ovolt, ApplicationConstants.Brands.Sharz },
                Permissions = new Dictionary<string, List<string>>
                {
                    ["global"] = new List<string> 
                    { 
                        ApplicationConstants.Permissions.UsersManage,
                        ApplicationConstants.Permissions.SystemSettings 
                    },
                    ["ovolt"] = new List<string> 
                    { 
                        ApplicationConstants.Permissions.ContentOvoltCreate,
                        ApplicationConstants.Permissions.ContentOvoltEdit,
                        ApplicationConstants.Permissions.FormsOvoltManage,
                        ApplicationConstants.Permissions.AnalyticsOvoltView 
                    },
                    ["sharz"] = new List<string> 
                    { 
                        ApplicationConstants.Permissions.ContentSharzCreate,
                        ApplicationConstants.Permissions.ContentSharzEdit,
                        ApplicationConstants.Permissions.ProductsManage,
                        ApplicationConstants.Permissions.QuotesView,
                        ApplicationConstants.Permissions.FormsSharzManage,
                        ApplicationConstants.Permissions.AnalyticsSharzView 
                    }
                },
                Status = "active",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            context.Users.Add(adminUser);

            // Add a test editor user
            var editorUser = new User
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Content Editor",
                Email = "editor@ovolt.com",
                PasswordHash = await authService.HashPasswordAsync("editor123"),
                Role = ApplicationConstants.Roles.Editor,
                BrandAccess = new List<string> { ApplicationConstants.Brands.Ovolt },
                Permissions = new Dictionary<string, List<string>>
                {
                    ["ovolt"] = new List<string> 
                    { 
                        ApplicationConstants.Permissions.ContentOvoltEdit,
                        ApplicationConstants.Permissions.FormsOvoltView 
                    }
                },
                Status = "active",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            context.Users.Add(editorUser);
        }

        // Seed sample form submissions if not exists
        if (!context.FormSubmissions.Any())
        {
            var sampleForms = new List<FormSubmission>
            {
                new FormSubmission
                {
                    Id = Guid.NewGuid().ToString(),
                    Type = ApplicationConstants.FormTypes.Contact,
                    Status = ApplicationConstants.FormStatuses.New,
                    Brand = ApplicationConstants.Brands.Ovolt,
                    Priority = "normal",
                    Data = new Dictionary<string, object>
                    {
                        ["name"] = "John Doe",
                        ["email"] = "john@example.com",
                        ["phone"] = "+905551234567",
                        ["message"] = "I'm interested in EV charging solutions for my business."
                    },
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new FormSubmission
                {
                    Id = Guid.NewGuid().ToString(),
                    Type = ApplicationConstants.FormTypes.Fleet,
                    Status = ApplicationConstants.FormStatuses.New,
                    Brand = ApplicationConstants.Brands.Ovolt,
                    Priority = "high",
                    Data = new Dictionary<string, object>
                    {
                        ["company"] = "ACME Transport",
                        ["contactName"] = "Jane Smith",
                        ["email"] = "jane@acme.com",
                        ["vehicleCount"] = 25,
                        ["requirements"] = "Need charging infrastructure for delivery fleet"
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1)
                },
                new FormSubmission
                {
                    Id = Guid.NewGuid().ToString(),
                    Type = ApplicationConstants.FormTypes.SolutionInquiry,
                    Status = ApplicationConstants.FormStatuses.New,
                    Brand = ApplicationConstants.Brands.Sharz,
                    Priority = "high",
                    Data = new Dictionary<string, object>
                    {
                        ["company"] = "TechCorp Industries",
                        ["contactName"] = "Ali Veli",
                        ["email"] = "ali@techcorp.com",
                        ["industry"] = "manufacturing",
                        ["useCase"] = "warehouse_energy",
                        ["budgetRange"] = "50000-100000"
                    },
                    CreatedAt = DateTime.UtcNow.AddHours(-2),
                    UpdatedAt = DateTime.UtcNow.AddHours(-2)
                }
            };

            context.FormSubmissions.AddRange(sampleForms);
        }

        // Seed sample products if not exists
        if (!context.Products.Any())
        {
            var sampleProducts = new List<Product>
            {
                new Product
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Sharz Pro 22kW AC Charger",
                    Description = "Professional AC charging solution for commercial use",
                    Category = "ac_chargers",
                    Segment = "b2b",
                    Brand = ApplicationConstants.Brands.Sharz,
                    Status = ApplicationConstants.ProductStatuses.Active,
                    Pricing = new ProductPricing
                    {
                        B2CPrice = 2500.00m,
                        B2BBasePrice = 2200.00m,
                        CostPrice = 1800.00m,
                        MarginPercent = 22.22m
                    },
                    Specifications = new Dictionary<string, object>
                    {
                        ["power"] = "22kW",
                        ["voltage"] = "400V",
                        ["current"] = "32A",
                        ["connector"] = "Type 2",
                        ["protection"] = "IP54"
                    },
                    Inventory = new ProductInventory
                    {
                        TotalStock = 150,
                        Available = 142,
                        Reserved = 8,
                        ReorderLevel = 20
                    },
                    Performance = new ProductPerformance
                    {
                        Views30d = 1250,
                        Inquiries30d = 23,
                        Quotes30d = 8,
                        ConversionRate = 1.84
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1)
                },
                new Product
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Sharz Ultra 50kW DC Fast Charger",
                    Description = "High-speed DC charging for rapid vehicle charging",
                    Category = "dc_chargers",
                    Segment = "b2b",
                    Brand = ApplicationConstants.Brands.Sharz,
                    Status = ApplicationConstants.ProductStatuses.Active,
                    Pricing = new ProductPricing
                    {
                        B2CPrice = 15000.00m,
                        B2BBasePrice = 13500.00m,
                        CostPrice = 11000.00m,
                        MarginPercent = 22.73m
                    },
                    Specifications = new Dictionary<string, object>
                    {
                        ["power"] = "50kW",
                        ["voltage"] = "200-1000V",
                        ["current"] = "125A",
                        ["connectors"] = new[] { "CCS", "CHAdeMO" },
                        ["protection"] = "IP54"
                    },
                    Inventory = new ProductInventory
                    {
                        TotalStock = 45,
                        Available = 38,
                        Reserved = 7,
                        ReorderLevel = 10
                    },
                    Performance = new ProductPerformance
                    {
                        Views30d = 890,
                        Inquiries30d = 34,
                        Quotes30d = 12,
                        ConversionRate = 3.82
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-45),
                    UpdatedAt = DateTime.UtcNow.AddDays(-2)
                }
            };

            context.Products.AddRange(sampleProducts);
        }

        // Seed sample stations if not exists
        if (!context.Stations.Any())
        {
            var sampleStations = new List<Station>
            {
                new Station
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Ovolt - Taksim Station",
                    Address = "Taksim Square, Beyoğlu, Istanbul",
                    Latitude = 41.0369,
                    Longitude = 28.9850,
                    Status = ApplicationConstants.StationStatuses.Operational,
                    Chargers = new List<Charger>
                    {
                        new Charger
                        {
                            Id = Guid.NewGuid().ToString(),
                            Type = "AC",
                            PowerKW = 22,
                            Status = "available",
                            ConnectorType = "Type2",
                            LastMaintenance = DateTime.UtcNow.AddDays(-15)
                        },
                        new Charger
                        {
                            Id = Guid.NewGuid().ToString(),
                            Type = "DC",
                            PowerKW = 50,
                            Status = "available",
                            ConnectorType = "CCS",
                            LastMaintenance = DateTime.UtcNow.AddDays(-10)
                        }
                    },
                    Hours = new Dictionary<string, string>
                    {
                        ["monday"] = "00:00-23:59",
                        ["tuesday"] = "00:00-23:59",
                        ["wednesday"] = "00:00-23:59",
                        ["thursday"] = "00:00-23:59",
                        ["friday"] = "00:00-23:59",
                        ["saturday"] = "00:00-23:59",
                        ["sunday"] = "00:00-23:59"
                    },
                    Contact = new StationContact
                    {
                        Phone = "+90212555000",
                        Email = "taksim@ovolt.com"
                    },
                    Amenities = new List<string> { "parking", "wifi", "restroom", "cafe" },
                    BrandVisibility = new List<string> { ApplicationConstants.Brands.Ovolt, ApplicationConstants.Brands.Sharz },
                    CreatedAt = DateTime.UtcNow.AddDays(-60),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1)
                }
            };

            context.Stations.AddRange(sampleStations);
        }

        // Seed sample charging sessions if not exists
        if (!context.ChargingSessions.Any())
        {
            // First save to get station and user IDs
            await context.SaveChangesAsync();
            
            var stations = context.Stations.ToList();
            var users = context.Users.ToList();
            
            if (stations.Any() && users.Any())
            {
                var adminUser = users.First();
                var editorUser = users.Count > 1 ? users[1] : adminUser;
                var station = stations.First();
                var chargers = station.Chargers.ToList();
                
                var random = new Random();
                var sampleSessions = new List<ChargingSession>();
                
                // Create sessions for the past 30 days
                for (int i = 0; i < 50; i++)
                {
                    var startTime = DateTime.UtcNow.AddDays(-random.Next(0, 30)).AddHours(-random.Next(0, 24));
                    var user = random.Next(2) == 0 ? adminUser : editorUser;
                    var charger = chargers[random.Next(chargers.Count)];
                    var duration = random.Next(15, 240); // 15 minutes to 4 hours
                    var endTime = startTime.AddMinutes(duration);
                    var isActive = i < 3 && random.Next(3) == 0; // Some active sessions
                    
                    var energyConsumed = random.NextDouble() * 80.0 + 5.0; // 5-85 kWh
                    var costPerKwh = 0.35 + (random.NextDouble() * 0.25); // $0.35-0.60 per kWh
                    var totalCost = energyConsumed * costPerKwh;
                    
                    var status = isActive ? (random.Next(2) == 0 ? "active" : "starting") : 
                               random.Next(10) == 0 ? "failed" : 
                               random.Next(20) == 0 ? "cancelled" : "completed";
                               
                    var session = new ChargingSession
                    {
                        Id = Guid.NewGuid().ToString(),
                        StationId = station.Id,
                        ChargerId = charger.Id,
                        ChargerType = charger.Type,
                        ConnectorType = charger.ConnectorType,
                        PowerKW = charger.PowerKW,
                        UserId = user.Id,
                        UserCardId = $"CARD-{random.Next(1000, 9999)}",
                        StartTime = startTime,
                        EndTime = isActive ? null : endTime,
                        EnergyConsumed = isActive ? (decimal)(energyConsumed * 0.6) : (decimal)energyConsumed,
                        TotalCost = isActive ? null : (decimal)totalCost,
                        Status = status,
                        FailureReason = status == "failed" ? "Connection timeout" : null,
                        BrandCode = random.Next(2) == 0 ? "ovolt" : "sharz",
                        MaxChargingAmount = random.Next(3) == 0 ? (decimal)(random.NextDouble() * 50 + 20) : null,
                        MaxChargingTime = random.Next(4) == 0 ? TimeSpan.FromHours(random.Next(2, 6)) : null,
                        SessionData = new Dictionary<string, object>
                        {
                            ["initialBatteryLevel"] = random.Next(10, 60),
                            ["targetBatteryLevel"] = random.Next(70, 100),
                            ["vehicleModel"] = new[] { "Tesla Model 3", "BMW i3", "Nissan Leaf", "Hyundai Kona" }[random.Next(4)]
                        },
                        CreatedAt = startTime,
                        UpdatedAt = isActive ? DateTime.UtcNow : endTime
                    };
                    
                    // Add real-time data for active sessions
                    if (isActive)
                    {
                        session.SessionData["realtimeData"] = new Dictionary<string, object>
                        {
                            ["currentPower"] = Math.Round(charger.PowerKW * (0.7 + random.NextDouble() * 0.3), 1),
                            ["currentVoltage"] = charger.Type == "DC" ? random.Next(380, 450) : random.Next(220, 240),
                            ["currentCurrent"] = Math.Round(random.NextDouble() * 32 + 16, 1),
                            ["energyConsumedSoFar"] = session.EnergyConsumed,
                            ["estimatedTimeRemaining"] = random.Next(30, 180),
                            ["status"] = status,
                            ["timestamp"] = DateTime.UtcNow
                        };
                    }
                    
                    sampleSessions.Add(session);
                }
                
                context.ChargingSessions.AddRange(sampleSessions);
            }
        }

        await context.SaveChangesAsync();
    }
}