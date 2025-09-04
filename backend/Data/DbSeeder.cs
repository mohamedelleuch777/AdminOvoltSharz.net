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

        await context.SaveChangesAsync();
    }
}