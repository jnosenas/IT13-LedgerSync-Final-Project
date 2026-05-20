using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using LedgerSync.Data.Models;

namespace LedgerSync.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // Only seed initial data if users don't exist
            bool hasInitialData = await context.Users.AnyAsync();

            // App startup runs migrations before seeding. Clear data in FK-safe order.
            if (!hasInitialData)
            {
                // Clear all data only if this is a fresh database
                await context.PayablePayments.ExecuteDeleteAsync();
                await context.AccountsPayables.ExecuteDeleteAsync();
                await context.TransactionItems.ExecuteDeleteAsync();
                await context.Transactions.ExecuteDeleteAsync();
                await context.Shifts.ExecuteDeleteAsync();
                await context.Expenses.ExecuteDeleteAsync();
                await context.Products.ExecuteDeleteAsync();
                await context.Users.ExecuteDeleteAsync();
                await context.Customers.ExecuteDeleteAsync();
                await context.Rewards.ExecuteDeleteAsync();
                await context.Stores.ExecuteDeleteAsync();
            }

            // Seed Store only if no data exists
            Store? store = null;
            if (!hasInitialData)
            {
                store = new Store
                {
                    StoreName = "Taperla Sari-Sari Store",
                    OwnerName = "Ken Son",
                    Address = "Davao City, Philippines",
                    ContactNumber = "09000000000",
                    SubscriptionStatus = "Active",
                    SubscriptionPlan = "Enterprise",
                    SubscriptionExpiryDate = DateTime.UtcNow.AddMonths(12),
                    PaymentProofPath = null,
                    CreatedAt = DateTime.UtcNow
                };
                context.Stores.Add(store);
                await context.SaveChangesAsync();
            }
            else
            {
                // Get existing store for product seeding
                store = await context.Stores.FirstOrDefaultAsync();
            }

            // Seed Users (Staff) only if no data exists
            if (!hasInitialData && store != null)
            {
                var superAdmin = new User
                {
                    FullName = "John Rick D. Nosenas",
                    Username = "superadmin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Role = "SuperAdmin",
                    StoreId = null,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                var financeAdmin = new User
                {
                    FullName = "Ken Son",
                    Username = "kenson",
                    Email = "kenson@taperla.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Role = "FinanceAdmin",
                    StoreId = store.StoreId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                var cashier = new User
                {
                    FullName = "Maria Santos",
                    Username = "cashier01",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Role = "Cashier",
                    StoreId = store.StoreId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                var manager = new User
                {
                    FullName = "Juan Dela Cruz",
                    Username = "manager01",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Role = "Manager",
                    StoreId = store.StoreId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                context.Users.AddRange(superAdmin, financeAdmin, manager, cashier);
                await context.SaveChangesAsync();

                // Seed Rewards
                var rewards = new List<Reward>
                {
                    new Reward
                    {
                        RewardName = "Free Coke 1.5L",
                        PointsRequired = 50,
                        Description = "Redeem for a free Coca-Cola 1.5L",
                        IsActive = true
                    },
                    new Reward
                    {
                        RewardName = "PHP 20 Discount Voucher",
                        PointsRequired = 30,
                        Description = "PHP 20 off your next purchase",
                        IsActive = true
                    },
                    new Reward
                    {
                        RewardName = "Free Gardenia Bread",
                        PointsRequired = 40,
                        Description = "Redeem for a free Gardenia white bread",
                        IsActive = true
                    }
                };

                context.Rewards.AddRange(rewards);
                await context.SaveChangesAsync();
            }

            // Seed Products if empty (regardless of other data)
            if (!context.Products.Any() && store != null)
            {
                var products = new List<Product>
                {
                    // Noodles & Instant Food
                    new Product { ProductName = "Lucky Me Pancit Canton Original", Category = "Noodles & Instant Food", UnitPrice = 15, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Lucky Me Chicken Noodle Soup", Category = "Noodles & Instant Food", UnitPrice = 15, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Nissin Wafers La Paz Batchoy", Category = "Noodles & Instant Food", UnitPrice = 18, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Monde Instant Mami Beef", Category = "Noodles & Instant Food", UnitPrice = 20, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Payless Shrimp Flavor", Category = "Noodles & Instant Food", UnitPrice = 12, StockQuantity = 50, StoreId = store.StoreId },

                    // Beverages
                    new Product { ProductName = "Coca-Cola 1.5L", Category = "Beverages", UnitPrice = 65, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Royal Tru-Orange 1L", Category = "Beverages", UnitPrice = 55, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Milo Powdered Drink Sachet 10s", Category = "Beverages", UnitPrice = 42, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Nestea Iced Tea Powder 25g", Category = "Beverages", UnitPrice = 12, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Summit Mineral Water 500ml", Category = "Beverages", UnitPrice = 18, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "C2 Green Tea Apple 500ml", Category = "Beverages", UnitPrice = 22, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Bear Brand Sterilized Milk 300ml", Category = "Beverages", UnitPrice = 30, StockQuantity = 50, StoreId = store.StoreId },

                    // Bread & Bakery
                    new Product { ProductName = "Gardenia Classic White Bread", Category = "Bread & Bakery", UnitPrice = 65, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Gardenia Wheat Bread", Category = "Bread & Bakery", UnitPrice = 72, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Skyflakes Crackers 30g", Category = "Bread & Bakery", UnitPrice = 12, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Fita Crackers 30g", Category = "Bread & Bakery", UnitPrice = 12, StockQuantity = 50, StoreId = store.StoreId },

                    // Condiments & Seasoning
                    new Product { ProductName = "Datu Puti Vinegar 250ml", Category = "Condiments & Seasoning", UnitPrice = 25, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Silver Swan Soy Sauce 200ml", Category = "Condiments & Seasoning", UnitPrice = 22, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Knorr Seasoning Sachet", Category = "Condiments & Seasoning", UnitPrice = 8, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "UFC Banana Ketchup 320g", Category = "Condiments & Seasoning", UnitPrice = 45, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Ajinomoto Seasoning 11g", Category = "Condiments & Seasoning", UnitPrice = 5, StockQuantity = 50, StoreId = store.StoreId },

                    // Household & Cleaning
                    new Product { ProductName = "Ariel Powder Detergent Sachet", Category = "Household & Cleaning", UnitPrice = 8, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Pride Dishwashing Liquid Sachet", Category = "Household & Cleaning", UnitPrice = 6, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Safeguard Bar Soap 90g", Category = "Household & Cleaning", UnitPrice = 35, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Colgate Toothpaste 40ml", Category = "Household & Cleaning", UnitPrice = 28, StockQuantity = 50, StoreId = store.StoreId },

                    // Snacks & Candy
                    new Product { ProductName = "Clover Chips 22g", Category = "Snacks & Candy", UnitPrice = 12, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Piattos Cheese 85g", Category = "Snacks & Candy", UnitPrice = 35, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Nova Country Cheddar 78g", Category = "Snacks & Candy", UnitPrice = 30, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Rebisco Crackers Assorted", Category = "Snacks & Candy", UnitPrice = 15, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "White Rabbit Candy pack", Category = "Snacks & Candy", UnitPrice = 20, StockQuantity = 50, StoreId = store.StoreId },

                    // Dairy & Eggs
                    new Product { ProductName = "Magnolia Fresh Milk 1L", Category = "Dairy & Eggs", UnitPrice = 85, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Egg per piece", Category = "Dairy & Eggs", UnitPrice = 9, StockQuantity = 50, StoreId = store.StoreId },
                    new Product { ProductName = "Alaska Evaporated Milk tall", Category = "Dairy & Eggs", UnitPrice = 42, StockQuantity = 50, StoreId = store.StoreId }
                };

                context.Products.AddRange(products);
                await context.SaveChangesAsync();
            }
        }
    }
}
