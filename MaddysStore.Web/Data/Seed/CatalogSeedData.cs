using MaddysStore.Web.Models;

namespace MaddysStore.Web.Data.Seed;

public static class CatalogSeedData
{
    // Fixed date so re-running migrations never shows the seed rows as changed.
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    // Product images: replace with official cover art you have permission to use.
    private const string Placeholder = "/images/products/placeholder.png";

    public static readonly Category[] Categories =
    {
        new() { Id = 1, Name = "Action", Description = "Fast-paced and adrenaline-fueled games." },
        new() { Id = 2, Name = "RPG", Description = "Role-playing adventures with deep stories." },
        new() { Id = 3, Name = "Sports", Description = "Football, basketball, baseball and racing titles." },
        new() { Id = 4, Name = "Accessories", Description = "Controllers and other gaming accessories." },
        new() { Id = 5, Name = "Gift Cards", Description = "Maddy's Store gift cards for any purchase." },
        new() { Id = 6, Name = "Consoles", Description = "Next-gen game consoles." }
    };

    public static readonly Platform[] Platforms =
    {
        new() { Id = 1, Name = "PC" },
        new() { Id = 2, Name = "PS5" },
        new() { Id = 3, Name = "Xbox" },
        new() { Id = 4, Name = "Switch" }
    };

    // Prices are approximate launch prices (USD). Check current prices before publishing.
    public static readonly Product[] Products =
    {
        new() { Id = 1, Name = "Resident Evil Requiem", Description = "Survival horror from Capcom. Was the best-selling game of early 2026.", Price = 69.99m, StockQuantity = 30, CategoryId = 1, PlatformId = 2, ImageUrl = "/images/products/resident-evil-requiem.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 2, Name = "Marvel's Wolverine", Description = "Action adventure starring Wolverine in a story set in the Marvel universe.", Price = 69.99m, StockQuantity = 25, CategoryId = 1, PlatformId = 2, ImageUrl = "/images/products/marvels-wolverine.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 3, Name = "Ghost of Yotei", Description = "Single-player open-world action game set in feudal Ezo.", Price = 69.99m, StockQuantity = 20, CategoryId = 1, PlatformId = 2, ImageUrl = "/images/products/ghost-of-yotei.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 4, Name = "Call of Duty: Black Ops 7", Description = "Fast multiplayer and campaign first-person shooter.", Price = 69.99m, StockQuantity = 30, CategoryId = 1, PlatformId = 3, ImageUrl = "/images/products/call-of-duty-black-ops-7.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 5, Name = "Code Vein II", Description = "Action RPG with anime-style characters and tough, fast combat.", Price = 59.99m, StockQuantity = 25, CategoryId = 2, PlatformId = 1, ImageUrl = "/images/products/code-vein-ii.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 6, Name = "Dragon Quest VII Reimagined", Description = "A remake of the classic role-playing adventure with updated visuals.", Price = 59.99m, StockQuantity = 15, CategoryId = 2, PlatformId = 4, ImageUrl = "/images/products/dragon-quest-vii-reimagined.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 7, Name = "NBA 2K26", Description = "Basketball simulation with online and career modes.", Price = 69.99m, StockQuantity = 20, CategoryId = 3, PlatformId = 2, ImageUrl = "/images/products/nba-2k26.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 8, Name = "Madden NFL 26", Description = "American football simulation from EA Sports.", Price = 69.99m, StockQuantity = 18, CategoryId = 3, PlatformId = 3, ImageUrl = "/images/products/madden-nfl-26.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 9, Name = "MLB The Show 26", Description = "Baseball simulation from San Diego Studio.", Price = 69.99m, StockQuantity = 12, CategoryId = 3, PlatformId = 2, ImageUrl = "/images/products/mlb-the-show-26.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 10, Name = "Mario Kart World", Description = "Kart racing on the Nintendo Switch 2 with a large open world.", Price = 79.99m, StockQuantity = 15, CategoryId = 3, PlatformId = 4, ImageUrl = "/images/products/mario-kart-world.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 11, Name = "DualSense Wireless Controller", Description = "Official PS5 controller with haptic feedback and adaptive triggers.", Price = 74.99m, StockQuantity = 10, CategoryId = 4, PlatformId = 2, ImageUrl = "/images/products/dualsense-controller.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 12, Name = "Xbox Wireless Controller", Description = "Official Xbox Series X|S controller with a textured grip.", Price = 64.99m, StockQuantity = 10, CategoryId = 4, PlatformId = 3, ImageUrl = "/images/products/xbox-controller.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 13, Name = "Nintendo Switch 2 Pro Controller", Description = "Official Pro Controller for Nintendo Switch 2.", Price = 74.99m, StockQuantity = 8, CategoryId = 4, PlatformId = 4, ImageUrl = "/images/products/switch-2-pro-controller.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 14, Name = "Maddy's Store Gift Card $25", Description = "Digital gift card delivered by email.", Price = 25.00m, StockQuantity = 100, CategoryId = 5, PlatformId = null, ImageUrl = "/images/products/gift-card-25.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 15, Name = "Maddy's Store Gift Card $50", Description = "Digital gift card delivered by email.", Price = 50.00m, StockQuantity = 100, CategoryId = 5, PlatformId = null, ImageUrl = "/images/products/gift-card-50.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 16, Name = "PlayStation 5", Description = "Sony PlayStation 5 game console.", Price = 499.99m, StockQuantity = 5, CategoryId = 6, PlatformId = 2, ImageUrl = "/images/products/ps5.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 17, Name = "Xbox Series X", Description = "Microsoft Xbox Series X game console.", Price = 599.99m, StockQuantity = 5, CategoryId = 6, PlatformId = 3, ImageUrl = "/images/products/xbox-series-x.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 18, Name = "Nintendo Switch 2", Description = "Nintendo Switch 2 handheld and home console.", Price = 449.99m, StockQuantity = 5, CategoryId = 6, PlatformId = 4, ImageUrl = "/images/products/switch-2.jpg", IsActive = true, CreatedAtUtc = SeedDate },
    };
}
