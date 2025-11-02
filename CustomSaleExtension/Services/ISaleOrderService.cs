using CustomSaleExtension.Data;
using CustomSaleExtension.DTOs;
using CustomSaleExtension.Models;

namespace CustomSaleExtension.Services
{
    public interface ISaleOrderService
    {
        Task<ApiResponse<SaleOrderDto>> CreateSaleOrderAsync(CreateSaleOrderDto dto);
        Task<ApiResponse<List<SaleOrderDto>>> GetLatestSaleOrdersAsync(int count = 10);
        Task<ApiResponse<bool>> CreateCreditNoteAsync(CreditNoteRequest request);
        Task<ApiResponse<int>> GetReturnDaysLimitAsync();
        Task<ApiResponse<bool>> UpdateReturnDaysLimitAsync(int days);
    }

}
