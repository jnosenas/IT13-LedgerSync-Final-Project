using LedgerSync.Data;
using LedgerSync.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace LedgerSync.Services
{
    public class TransactionService
    {
        private readonly AppDbContext _dbContext;

        public TransactionService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TransactionResult> FinalizeTransactionAsync(TransactionRequest request)
        {
            // Validate active shift exists
            // Query matches Shifts.razor: same CashierId, same StoreId, open (ClosedAt null AND Status Open)
            var openShift = await _dbContext.Shifts
                .FirstOrDefaultAsync(s =>
                    s.CashierId == request.CashierId &&
                    s.StoreId == request.StoreId &&
                    s.ClosedAt == null);

            if (openShift == null)
            {
                return new TransactionResult
                {
                    Success = false,
                    ErrorMessage = $"No active shift found for CashierID={request.CashierId}, StoreID={request.StoreId}. Please open a shift in Shift Management before processing transactions."
                };
            }

            // Validate amount tendered is sufficient for cash payments
            if (request.PaymentMethod == "Cash" && request.AmountTendered < request.CartTotal)
            {
                return new TransactionResult
                {
                    Success = false,
                    ErrorMessage = "Insufficient amount tendered. Please enter a valid amount."
                };
            }

            var tenderedAmount = request.AmountTendered;
            var changeAmount = tenderedAmount - request.CartTotal;

            // Begin atomic transaction
            using var efTransaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                // Create transaction record
                var transaction = new Transaction
                {
                    StoreId = request.StoreId,
                    CashierId = request.CashierId,
                    CustomerId = request.CustomerId,
                    ShiftId = openShift.ShiftId,
                    TransactionDate = DateTime.UtcNow,
                    TotalAmount = request.CartTotal,
                    AmountTendered = tenderedAmount,
                    Change = changeAmount,
                    PaymentMethod = request.PaymentMethod,
                    Status = "Completed"
                };

                _dbContext.Transactions.Add(transaction);
                await _dbContext.SaveChangesAsync();

                // Add transaction items and update stock
                foreach (var item in request.CartItems)
                {
                    var transactionItem = new TransactionItem
                    {
                        TransactionId = transaction.TransactionId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        Subtotal = item.Subtotal
                    };
                    _dbContext.TransactionItems.Add(transactionItem);

                    // Update product stock
                    var product = await _dbContext.Products.FindAsync(item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity -= item.Quantity;
                        product.UpdatedAt = DateTime.UtcNow;
                    }
                }

                // Award loyalty points and record purchase if customer is linked
                int pointsEarned = 0;
                string? customerNameForReceipt = null;
                if (request.CustomerId.HasValue)
                {
                    var customer = await _dbContext.Customers.FindAsync(request.CustomerId.Value);
                    if (customer != null)
                    {
                        pointsEarned = (int)(request.CartTotal / 10);
                        customer.LoyaltyPoints += pointsEarned;
                        customer.TotalSpent += request.CartTotal;
                        _dbContext.Customers.Update(customer);
                        customerNameForReceipt = customer.FullName;
                    }
                }

                // Update shift totals reactively
                openShift.TotalSales += request.CartTotal;

                // Track cash vs digital sales
                if (request.PaymentMethod == "Cash")
                {
                    openShift.CashSales += request.CartTotal;
                }
                else if (request.PaymentMethod == "GCash" || request.PaymentMethod == "Maya")
                {
                    openShift.DigitalSales += request.CartTotal;
                }

                _dbContext.Shifts.Update(openShift);

                await _dbContext.SaveChangesAsync();

                // Commit transaction if everything succeeded
                await efTransaction.CommitAsync();

                // Return successful result
                return new TransactionResult
                {
                    Success = true,
                    TransactionId = transaction.TransactionId,
                    TransactionDate = transaction.TransactionDate,
                    TotalAmount = transaction.TotalAmount,
                    PointsEarned = pointsEarned,
                    CustomerName = customerNameForReceipt
                };
            }
            catch (Exception ex)
            {
                await efTransaction.RollbackAsync();
                return new TransactionResult
                {
                    Success = false,
                    ErrorMessage = $"An error occurred while processing the transaction: {ex.Message}"
                };
            }
        }
    }

    // DTO for transaction request
    public class TransactionRequest
    {
        public int StoreId { get; set; }
        public int CashierId { get; set; }
        public int? CustomerId { get; set; }
        public decimal CartTotal { get; set; }
        public decimal AmountTendered { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public List<CartItemDto> CartItems { get; set; } = new();
    }

    // DTO for cart items
    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }
    }

    // DTO for transaction result
    public class TransactionResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public int TransactionId { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int PointsEarned { get; set; }
        public string? CustomerName { get; set; }
    }
}
