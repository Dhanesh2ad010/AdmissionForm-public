using QRCoder;
using System.IO;

namespace AdmissionForm.Services
{
    public class QrCodeService
    {
        public byte[] GenerateQrCode(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("QR code URL cannot be null or empty.", nameof(url));

            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
            var qrCode = new BitmapByteQRCode(qrCodeData);
            return qrCode.GetGraphic(20);
        }


        public string GeneratePngBase64(string url)
        {
            var pngBytes = GenerateQrCode(url);
            return Convert.ToBase64String(pngBytes);
        }
    }
}