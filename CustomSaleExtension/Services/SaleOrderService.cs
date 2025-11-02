using CustomSaleExtension.Data;
using CustomSaleExtension.DTOs;
using CustomSaleExtension.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomSaleExtension.Services
{
    public class SaleOrderService : ISaleOrderService
    {
        private readonly ApplicationDbContext _context;

        public SaleOrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Create a new Sale Order with an automatically generated Delivery Note
        public async Task<ApiResponse<SaleOrderDto>> CreateSaleOrderAsync(CreateSaleOrderDto dto)
        {
            try
            {
                // Check if the customer exists
                var partner = await _context.Partners.FindAsync(dto.PartnerId);
                if (partner == null)
                {
                    return new ApiResponse<SaleOrderDto>
                    {
                        Success = false,
                        Message = "Customer not found"
                    };
                }

                // Calculate total amount
                decimal totalAmount = 0;
                var orderLines = new List<OrderLine>();

                foreach (var line in dto.OrderLines)
                {
                    var subtotal = line.Quantity * line.UnitPrice;
                    totalAmount += subtotal;

                    orderLines.Add(new OrderLine
                    {
                        ProductName = line.ProductName,
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice,
                        Subtotal = subtotal
                    });
                }

                // Generate Delivery Note automatically
                var deliveryNote = $"Delivery note automatically generated on {DateTime.Now:dd/MM/yyyy HH:mm}. Customer: {partner.Name}";

                // Create Sale Order
                var saleOrder = new SaleOrder
                {
                    Name = dto.Name,
                    PartnerId = dto.PartnerId,
                    AmountTotal = totalAmount,
                    DeliveryNote = deliveryNote,
                    OrderDate = DateTime.Now,
                    OrderLines = orderLines
                };

                _context.SaleOrders.Add(saleOrder);
                await _context.SaveChangesAsync();

                // Load related data
                await _context.Entry(saleOrder).Reference(s => s.Partner).LoadAsync();

                var result = new SaleOrderDto
                {
                    Id = saleOrder.Id,
                    Name = saleOrder.Name,
                    PartnerId = saleOrder.PartnerId,
                    PartnerName = saleOrder.Partner?.Name ?? "",
                    AmountTotal = saleOrder.AmountTotal,
                    DeliveryNote = saleOrder.DeliveryNote,
                    OrderDate = saleOrder.OrderDate,
                    OrderLines = saleOrder.OrderLines.Select(ol => new OrderLineDto
                    {
                        Id = ol.Id,
                        ProductName = ol.ProductName,
                        Quantity = ol.Quantity,
                        UnitPrice = ol.UnitPrice,
                        Subtotal = ol.Subtotal
                    }).ToList()
                };

                return new ApiResponse<SaleOrderDto>
                {
                    Success = true,
                    Message = "Sale order created successfully",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<SaleOrderDto>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                };
            }
        }

        // Get the latest sale orders
        public async Task<ApiResponse<List<SaleOrderDto>>> GetLatestSaleOrdersAsync(int count = 10)
        {
            try
            {
                var orders = await _context.SaleOrders
                    .Include(s => s.Partner)
                    .Include(s => s.OrderLines)
                    .OrderByDescending(s => s.OrderDate)
                    .Take(count)
                    .Select(s => new SaleOrderDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        PartnerId = s.PartnerId,
                        PartnerName = s.Partner != null ? s.Partner.Name : "",
                        AmountTotal = s.AmountTotal,
                        DeliveryNote = s.DeliveryNote,
                        OrderDate = s.OrderDate,
                        OrderLines = s.OrderLines.Select(ol => new OrderLineDto
                        {
                            Id = ol.Id,
                            ProductName = ol.ProductName,
                            Quantity = ol.Quantity,
                            UnitPrice = ol.UnitPrice,
                            Subtotal = ol.Subtotal
                        }).ToList()
                    })
                    .ToListAsync();

                return new ApiResponse<List<SaleOrderDto>>
                {
                    Success = true,
                    Message = "Data retrieved successfully",
                    Data = orders
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<SaleOrderDto>>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                };
            }
        }

        // Create Credit Note with date validation
        public async Task<ApiResponse<bool>> CreateCreditNoteAsync(CreditNoteRequest request)
        {
            try
            {
                var saleOrder = await _context.SaleOrders.FindAsync(request.SaleOrderId);
                if (saleOrder == null)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Sale order not found"
                    };
                }

                if (saleOrder.IsReturned)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "This sale order has already been returned"
                    };
                }

                // Get allowed return days limit
                var settings = await _context.SystemSettings.FirstOrDefaultAsync();
                var daysLimit = settings?.ReturnDaysLimit ?? 30;

                // Calculate difference between current date and order date
                var daysDifference = (DateTime.Now - saleOrder.OrderDate).Days;

                if (daysDifference > daysLimit)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = $"Invoice cannot be returned. Exceeded the allowed limit ({daysLimit} days). Difference: {daysDifference} days"
                    };
                }

                // Update sale order status
                saleOrder.IsReturned = true;
                saleOrder.ReturnDate = DateTime.Now;
                saleOrder.DeliveryNote += $"\n\nCredit Note created on {DateTime.Now:dd/MM/yyyy HH:mm}. Reason: {request.Reason}";

                await _context.SaveChangesAsync();

                return new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Credit Note created successfully",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                };
            }
        }

        // Get allowed return days limit
        public async Task<ApiResponse<int>> GetReturnDaysLimitAsync()
        {
            try
            {
                var settings = await _context.SystemSettings.FirstOrDefaultAsync();
                var days = settings?.ReturnDaysLimit ?? 30;

                return new ApiResponse<int>
                {
                    Success = true,
                    Message = "Settings retrieved successfully",
                    Data = days
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<int>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                };
            }
        }

        // Update allowed return days limit
        public async Task<ApiResponse<bool>> UpdateReturnDaysLimitAsync(int days)
        {
            try
            {
                if (days < 1)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Days must be greater than zero"
                    };
                }

                var settings = await _context.SystemSettings.FirstOrDefaultAsync();
                if (settings == null)
                {
                    settings = new SystemSettings { ReturnDaysLimit = days };
                    _context.SystemSettings.Add(settings);
                }
                else
                {
                    settings.ReturnDaysLimit = days;
                    settings.LastUpdated = DateTime.Now;
                }

                await _context.SaveChangesAsync();

                return new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Settings updated successfully",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                };
            }
        }
    }
}
