using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TechXpress.Data.Constants;
using TechXpress.Data.Context;
using TechXpress.Data.Entities;

namespace TechXpress.Data.Seed;

/// <summary>
/// Seeds initial Roles, Admin &amp; Demo Customer accounts, Categories, Products, and Promotions.
/// Safely upserts seeded categories, products, and promotions on startup so existing databases
/// automatically receive new items and matched product images without manual intervention.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Apply any pending EF Core migrations automatically
        await context.Database.MigrateAsync();

        // 1. Seed Roles (Admin, Customer)
        string[] roles = [AppConstants.Roles.Admin, AppConstants.Roles.Customer];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // 2. Seed Default Admin Account
        var adminEmail = "admin@techxpress.com";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "TechXpress Admin",
                PhoneNumber = "01000000001",
                City = "Cairo",
                Address = "TechXpress HQ, Cairo, Egypt",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, "Admin@123");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, AppConstants.Roles.Admin);
        }

        // 3. Seed Demo Customer Account
        var customerEmail = "sara@example.com";
        if (await userManager.FindByEmailAsync(customerEmail) is null)
        {
            var customer = new ApplicationUser
            {
                UserName = customerEmail,
                Email = customerEmail,
                FullName = "Sara Ahmed",
                PhoneNumber = "01012345678",
                City = "Cairo",
                Address = "123 Main Street, Nasr City, Cairo, Egypt",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(customer, "Customer@123");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(customer, AppConstants.Roles.Customer);
        }

        // 4. Upsert Categories
        var seedCategories = new List<Category>
        {
            new() { Name = "Smartphones", Description = "Latest flagship and budget smartphones" },
            new() { Name = "Laptops", Description = "High-performance laptops for work and gaming" },
            new() { Name = "Cameras", Description = "Mirrorless, DSLR cameras and action gear" },
            new() { Name = "Accessories", Description = "Headphones, earbuds, chargers and peripherals" },
            new() { Name = "Gaming", Description = "Consoles, controllers and gaming gear" },
            new() { Name = "Smart Watches", Description = "Fitness trackers and smart wearables" }
        };

        foreach (var cat in seedCategories)
        {
            if (!await context.Categories.AnyAsync(c => c.Name == cat.Name))
            {
                await context.Categories.AddAsync(cat);
            }
        }
        await context.SaveChangesAsync();

        // 5. Upsert Rich Product Catalog with Matched Product Images
        var cats = await context.Categories.ToDictionaryAsync(c => c.Name, c => c.CategoryId);

        var seedProducts = new List<Product>
        {
            // Smartphones
            new()
            {
                Name = "iPhone 16",
                Brand = "Apple",
                CategoryId = cats["Smartphones"],
                Price = 49999,
                OldPrice = 59999,
                StockQuantity = 12,
                Description = "Experience the next generation of innovation with the iPhone 16. Featuring a powerful A18 chip, an improved 48 MP camera system and all-day battery life.",
                Specifications = "Display:6.1-inch OLED|Chip:A18|Storage:128 GB|Camera:48 MP main|Battery:All-day battery life",
                ImageUrl = "/images/products/iphone-16.jpg",
                IsActive = true
            },
            new()
            {
                Name = "Samsung Galaxy S25",
                Brand = "Samsung",
                CategoryId = cats["Smartphones"],
                Price = 44999,
                StockQuantity = 25,
                Description = "Flagship Android smartphone with Galaxy AI, crisp Dynamic AMOLED 2X display and pro-grade triple camera.",
                Specifications = "Display:6.2-inch Dynamic AMOLED|Chip:Snapdragon 8 Elite|Storage:256 GB|Camera:50 MP triple|Battery:4000 mAh",
                ImageUrl = "/images/products/samsung-galaxy-s25.jpg",
                IsActive = true
            },
            new()
            {
                Name = "Google Pixel 9 Pro",
                Brand = "Google",
                CategoryId = cats["Smartphones"],
                Price = 46999,
                OldPrice = 51999,
                StockQuantity = 14,
                Description = "Powered by Google Tensor G4 with Gemini AI built in, Super Actua display, and pro triple rear camera system.",
                Specifications = "Display:6.3-inch Super Actua OLED|Chip:Google Tensor G4|Storage:256 GB|Camera:50 MP + 48 MP + 48 MP|OS:Android 15",
                ImageUrl = "/images/products/google-pixel-9-pro.jpg",
                IsActive = true
            },

            // Laptops
            new()
            {
                Name = "Dell Inspiron 15",
                Brand = "Dell",
                CategoryId = cats["Laptops"],
                Price = 28999,
                StockQuantity = 15,
                Description = "Reliable everyday laptop built for productivity, study, and smooth multitasking.",
                Specifications = "Display:15.6-inch FHD|Processor:Intel Core i7|RAM:16 GB|Storage:512 GB SSD|OS:Windows 11",
                ImageUrl = "/images/products/dell-inspiron-15.jpg",
                IsActive = true
            },
            new()
            {
                Name = "MacBook Air M4",
                Brand = "Apple",
                CategoryId = cats["Laptops"],
                Price = 62999,
                OldPrice = 67999,
                StockQuantity = 4,
                Description = "Ultra-thin and light laptop powered by the Apple M4 chip with exceptional battery life.",
                Specifications = "Display:13.6-inch Liquid Retina|Chip:Apple M4|RAM:16 GB|Storage:512 GB SSD|Battery:Up to 18 hours",
                ImageUrl = "/images/products/macbook-air-m4.jpg",
                IsActive = true
            },
            new()
            {
                Name = "ASUS ROG Strix G16",
                Brand = "ASUS",
                CategoryId = cats["Laptops"],
                Price = 74999,
                StockQuantity = 9,
                Description = "Esports-ready gaming laptop featuring NVIDIA GeForce RTX 4070 graphics, 240Hz Nebula display, and Tri-Fan cooling.",
                Specifications = "Display:16-inch QHD+ 240Hz|Processor:Intel Core i9-14900HX|GPU:RTX 4070 8GB|RAM:16 GB DDR5|Storage:1 TB NVMe SSD",
                ImageUrl = "/images/products/asus-rog-strix-g16.jpg",
                IsActive = true
            },

            // Cameras
            new()
            {
                Name = "Canon EOS R50",
                Brand = "Canon",
                CategoryId = cats["Cameras"],
                Price = 39999,
                StockQuantity = 3,
                Description = "Compact mirrorless camera designed for creators, vlogging, and sharp photography.",
                Specifications = "Sensor:24.2 MP APS-C|Video:4K 30p|Autofocus:Dual Pixel CMOS AF II|Mount:RF-S|Weight:375 g",
                ImageUrl = "/images/products/canon-eos-r50.jpg",
                IsActive = true
            },
            new()
            {
                Name = "Sony Alpha a7 IV",
                Brand = "Sony",
                CategoryId = cats["Cameras"],
                Price = 98500,
                OldPrice = 105000,
                StockQuantity = 6,
                Description = "Hybrid full-frame mirrorless powerhouse with 33 MP Exmor R CMOS sensor and 4K 60p video recording.",
                Specifications = "Sensor:33 MP Full-Frame|Video:4K 60p 10-bit|Stabilization:5-Axis IBIS|Mount:Sony E|Autofocus:759-point Hybrid AF",
                ImageUrl = "/images/products/sony-alpha-a7-iv.jpg",
                IsActive = true
            },
            new()
            {
                Name = "DJI Osmo Pocket 3",
                Brand = "DJI",
                CategoryId = cats["Cameras"],
                Price = 26499,
                StockQuantity = 11,
                Description = "Pocket-sized 1-inch CMOS gimbal camera with rotatable 2-inch OLED touchscreen for ultra-smooth 4K vlogging.",
                Specifications = "Sensor:1-inch CMOS|Video:4K 120fps|Stabilization:3-Axis Mechanical Gimbal|Screen:2-inch Rotatable OLED|Weight:179 g",
                ImageUrl = "/images/products/dji-osmo-pocket-3.jpg",
                IsActive = true
            },

            // Accessories & Audio
            new()
            {
                Name = "Sony WH-1000XM5",
                Brand = "Sony",
                CategoryId = cats["Accessories"],
                Price = 14999,
                OldPrice = 16999,
                StockQuantity = 40,
                Description = "Industry-leading noise cancelling wireless headphones with crystal-clear call quality.",
                Specifications = "Type:Over-Ear Wireless|ANC:Multi-microphone ANC|Battery:30 hours|Charging:USB-C Fast Charge|Bluetooth:5.2",
                ImageUrl = "/images/products/sony-wh1000xm5.jpg",
                IsActive = true
            },
            new()
            {
                Name = "AirPods Pro 2",
                Brand = "Apple",
                CategoryId = cats["Accessories"],
                Price = 11999,
                StockQuantity = 31,
                Description = "Active Noise Cancellation earbuds with Adaptive Transparency and MagSafe USB-C charging case.",
                Specifications = "Chip:Apple H2|ANC:Active Noise Cancellation|Battery:Up to 30 hours with case|Water Resistance:IP54|Port:USB-C",
                ImageUrl = "/images/products/airpods-pro-2.jpg",
                IsActive = true
            },
            new()
            {
                Name = "Anker 737 Power Bank 24K",
                Brand = "Anker",
                CategoryId = cats["Accessories"],
                Price = 5499,
                OldPrice = 6299,
                StockQuantity = 22,
                Description = "Ultra-powerful 140W bi-directional USB-C portable charger with smart digital display and 24,000mAh capacity.",
                Specifications = "Capacity:24000 mAh|Max Output:140W USB-C PD 3.1|Ports:2x USB-C, 1x USB-A|Display:Smart LCD Status|Compatibility:Laptops & Phones",
                ImageUrl = "/images/products/anker-737-powerbank.jpg",
                IsActive = true
            },

            // Gaming
            new()
            {
                Name = "PlayStation 5",
                Brand = "Sony",
                CategoryId = cats["Gaming"],
                Price = 27999,
                StockQuantity = 8,
                Description = "Next-gen gaming console with ultra-high-speed SSD, ray tracing and DualSense wireless controller.",
                Specifications = "Storage:1 TB SSD|Resolution:Up to 4K 120Hz|Audio:Tempest 3D AudioTech|Controller:DualSense Wireless|Drive:Ultra HD Blu-ray",
                ImageUrl = "/images/products/playstation-5.jpg",
                IsActive = true
            },
            new()
            {
                Name = "Xbox Series X",
                Brand = "Microsoft",
                CategoryId = cats["Gaming"],
                Price = 26499,
                OldPrice = 28999,
                StockQuantity = 5,
                Description = "The fastest, most powerful Xbox ever with true 4K gaming, 12 teraflops of processing power, and Quick Resume.",
                Specifications = "Storage:1 TB Custom NVMe SSD|Resolution:True 4K up to 120fps|GPU:12 TFLOPS RDNA 2|Drive:4K UHD Blu-ray|Audio:Spatial Sound",
                ImageUrl = "/images/products/xbox-series-x.jpg",
                IsActive = true
            },
            new()
            {
                Name = "Nintendo Switch OLED",
                Brand = "Nintendo",
                CategoryId = cats["Gaming"],
                Price = 18499,
                StockQuantity = 0, // Out of stock example
                Description = "Play at home or on the go with a vibrant 7-inch OLED screen, wide adjustable stand, and enhanced audio.",
                Specifications = "Display:7-inch OLED|Storage:64 GB internal|Modes:TV, Tabletop, Handheld|Battery:Up to 9 hours|Dock:Wired LAN port",
                ImageUrl = "/images/products/nintendo-switch-oled.jpg",
                IsActive = true
            },

            // Smart Watches
            new()
            {
                Name = "Apple Watch Series 10",
                Brand = "Apple",
                CategoryId = cats["Smart Watches"],
                Price = 17999,
                StockQuantity = 2, // Low stock example
                Description = "Thinnest Apple Watch ever with our largest display, advanced health sensors, and fast charging.",
                Specifications = "Display:Wide-angle OLED|Case:46mm Aluminum|Water Resistance:50m|Health:ECG & Sleep Tracking|Battery:18 hours",
                ImageUrl = "/images/products/apple-watch-series-10.jpg",
                IsActive = true
            },
            new()
            {
                Name = "Samsung Galaxy Watch 7",
                Brand = "Samsung",
                CategoryId = cats["Smart Watches"],
                Price = 13499,
                OldPrice = 14999,
                StockQuantity = 16,
                Description = "Sleek circular smartwatch powered by a 3nm processor, Galaxy AI Energy Score, and Dual-Frequency GPS.",
                Specifications = "Display:1.5-inch Super AMOLED|Size:44mm Armor Aluminum|Processor:Exynos W1000 3nm|Water Resistance:5ATM + IP68|Sensors:BioActive Health",
                ImageUrl = "/images/products/samsung-galaxy-watch-7.jpg",
                IsActive =true
            },
            new()
            {
                Name = "Garmin Forerunner 265",
                Brand = "Garmin",
                CategoryId = cats["Smart Watches"],
                Price = 21999,
                StockQuantity = 7,
                Description = "Dedicated GPS running smartwatch with brilliant AMOLED touchscreen, training readiness, and multi-day battery.",
                Specifications = "Display:1.3-inch AMOLED|GPS:Multi-band GNSS|Battery:Up to 13 days|Water Rating:5 ATM|Metrics:VO2 Max & HRV Status",
                ImageUrl = "/images/products/garmin-forerunner-265.jpg",
                IsActive = true
            }
        };

        var existingProducts = await context.Products.ToListAsync();
        foreach (var seed in seedProducts)
        {
            var existing = existingProducts.FirstOrDefault(p => p.Name == seed.Name);
            if (existing is null)
            {
                await context.Products.AddAsync(seed);
            }
            else
            {
                // Refresh image URL and catalog details on existing seed products
                existing.ImageUrl = seed.ImageUrl;
                existing.Brand = seed.Brand;
                existing.CategoryId = seed.CategoryId;
                existing.Description = seed.Description;
                existing.Specifications = seed.Specifications;
                existing.OldPrice = seed.OldPrice;
                existing.IsActive = seed.IsActive;
                if (existing.Name == "PlayStation 5" && existing.StockQuantity == 0)
                {
                    existing.StockQuantity = seed.StockQuantity;
                }
                context.Products.Update(existing);
            }
        }
        await context.SaveChangesAsync();

        // 6. Upsert Promotions (Automatic threshold discount + Promo Code)
        var seedPromotions = new List<Promotion>
        {
            new()
            {
                Code = "AUTO5000",
                DiscountType = AppConstants.DiscountTypes.FixedAmount,
                DiscountValue = 5000m,
                MinOrderAmount = 50000m,
                StartDate = DateTime.UtcNow.AddDays(-7),
                EndDate = DateTime.UtcNow.AddYears(1),
                IsActive = true
            },
            new()
            {
                Code = "TECH10",
                DiscountType = AppConstants.DiscountTypes.Percentage,
                DiscountValue = 10m,
                MinOrderAmount = 1000m,
                StartDate = DateTime.UtcNow.AddDays(-7),
                EndDate = DateTime.UtcNow.AddYears(1),
                IsActive = true
            }
        };

        foreach (var promo in seedPromotions)
        {
            if (!await context.Promotions.AnyAsync(p => p.Code == promo.Code))
            {
                await context.Promotions.AddAsync(promo);
            }
        }
        await context.SaveChangesAsync();
    }
}
