using CustomSaleExtension.DTOs;
using CustomSaleExtension.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomSaleExtension.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleOrderController : ControllerBase
    {
        private readonly ISaleOrderService _saleOrderService;
        private readonly IPdfService _pdfService;

        public SaleOrderController(ISaleOrderService saleOrderService, IPdfService pdfService)
        {
            _saleOrderService = saleOrderService;
            _pdfService = pdfService;
        }

        /// <summary>
        /// إنشاء طلب مبيعات جديد
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateSaleOrder([FromBody] CreateSaleOrderDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _saleOrderService.CreateSaleOrderAsync(dto);

            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        /// <summary>
        /// الحصول على آخر 10 طلبات مبيعات (أو حسب العدد المحدد)
        /// يرجع: name, partner_id, amount_total, delivery_note
        /// </summary>
        [HttpGet("latest")]
        public async Task<IActionResult> GetLatestSaleOrders([FromQuery] int count = 10)
        {
            if (count < 1 || count > 100)
            {
                return BadRequest(new { message = "العدد يجب أن يكون بين 1 و 100" });
            }

            var result = await _saleOrderService.GetLatestSaleOrdersAsync(count);

            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        /// <summary>
        /// توليد تقرير PDF لطلب مبيعات
        /// </summary>
        [HttpGet("{id}/pdf")]
        public async Task<IActionResult> GeneratePdfReport(int id)
        {
            try
            {
                var pdfBytes = await _pdfService.GenerateSaleOrderPdfAsync(id);
                return File(pdfBytes, "application/pdf", $"SaleOrder_{id}_Report.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// إنشاء إشعار دائن (Credit Note) مع التحقق من عدد الأيام
        /// </summary>
        [HttpPost("credit-note")]
        public async Task<IActionResult> CreateCreditNote([FromBody] CreditNoteRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _saleOrderService.CreateCreditNoteAsync(request);

            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class SettingsController : ControllerBase
    {
        private readonly ISaleOrderService _saleOrderService;

        public SettingsController(ISaleOrderService saleOrderService)
        {
            _saleOrderService = saleOrderService;
        }

        /// <summary>
        /// الحصول على عدد الأيام المتاحة لاسترجاع الفاتورة
        /// </summary>
        [HttpGet("return-days-limit")]
        public async Task<IActionResult> GetReturnDaysLimit()
        {
            var result = await _saleOrderService.GetReturnDaysLimitAsync();

            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        /// <summary>
        /// تحديث عدد الأيام المتاحة لاسترجاع الفاتورة
        /// </summary>
        [HttpPut("return-days-limit")]
        public async Task<IActionResult> UpdateReturnDaysLimit([FromBody] UpdateSettingsDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _saleOrderService.UpdateReturnDaysLimitAsync(dto.ReturnDaysLimit);

            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
    }
}
