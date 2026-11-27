using _bk12.Models.Payment;
using kh.gov.nbc.bakong_khqr;
using kh.gov.nbc.bakong_khqr.model;
using QRCoder;

namespace _bk12.Services.Payment
{
    public class KHQRService
    {
        public KHQRResult GenerateMerchant(
            string accountId,
            string merchantId,
            string acquiringBank,
            string merchantName,
            decimal amount,
            DateTime expirationTimestamp)
        {
            var merchantInfo = new MerchantInfo
            {
                BakongAccountID = accountId,
                MerchantID = merchantId,
                AcquiringBank = acquiringBank,
                Currency = KHQRCurrency.USD,
                Amount = (double)amount,
                MerchantName = merchantName,
                ExpirationTimestamp =
                    new DateTimeOffset(expirationTimestamp)
                        .ToUnixTimeMilliseconds()
            };

            var response = BakongKHQR.GenerateMerchant(merchantInfo);

            if (response.Status.Code != 0 ||response.Data == null ||string.IsNullOrEmpty(response.Data.QR) ||string.IsNullOrEmpty(response.Data.MD5))
            {
                throw new InvalidOperationException("KHQR generation failed.");
            }

            string payload = response.Data.QR;

            using QRCodeGenerator generator = new QRCodeGenerator();
            using QRCodeData qrData = generator.CreateQrCode(
                payload, QRCodeGenerator.ECCLevel.Q);

            byte[] qrImage = new PngByteQRCode(qrData).GetGraphic(20);

            return new KHQRResult
            {
                Payload = payload,
                MD5 = response.Data.MD5,
                QRImage = qrImage
            };
        }
    }
}
