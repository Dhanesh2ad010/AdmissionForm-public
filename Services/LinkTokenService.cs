using Microsoft.AspNetCore.DataProtection;
using System.Text.Json;

namespace AdmissionForm.Services
{
    // Services/LinkTokenService.cs
    public class LinkTokenService : ILinkTokenService
    {
        private readonly ITimeLimitedDataProtector _protector;
        private const string Purpose = "AdmissionForm.UploadPageToken";

        public LinkTokenService(IDataProtectionProvider provider)
        {
            _protector = provider.CreateProtector(Purpose).ToTimeLimitedDataProtector();
        }

        public string CreateUploadToken(string aadhaar, TimeSpan lifetime)
        {
            return _protector.Protect(aadhaar, lifetime);
        }

        public (bool ok, string aadhaar, string? error) ValidateToken(string token)
        {
            try
            {
                var aadhaar = _protector.Unprotect(token);
                return (true, aadhaar, null);
            }
            catch (Exception ex)
            {
                return (false, "", ex.Message);
            }
        }
    }

}
