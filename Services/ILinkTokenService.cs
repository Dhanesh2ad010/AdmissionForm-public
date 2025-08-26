using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography;
using System.Text;


namespace AdmissionForm.Services
{
    public interface ILinkTokenService
    {
        string CreateUploadToken(string aadhaar, TimeSpan lifetime);
        (bool ok, string aadhaar, string? error) ValidateToken(string token);
    }


}
