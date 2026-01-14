using WebsiteSmartHealthHome.Models.VnPay;

namespace WebsiteSmartHealthHome.Services.VnPay
{
    public interface IVnPayService
    {
        string CreatePaymentUrl(PaymentInformationModel model, HttpContext context);
        PaymentResponseModel PaymentExecute(IQueryCollection collections);

    }
}
