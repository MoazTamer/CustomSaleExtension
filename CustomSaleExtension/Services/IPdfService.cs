using CustomSaleExtension.Data;
using System.Reflection.Metadata;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace CustomSaleExtension.Services
{
    public interface IPdfService
    {
        Task<byte[]> GenerateSaleOrderPdfAsync(int saleOrderId);
    }
}
