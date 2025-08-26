using static AdmissionForm.Pages_Admission.CreateModel;
using System.Text.Json;
namespace AdmissionForm.Services
{
    public class AdmissionSessionService : IAdmissionSessionService
    {
        private const string Key = "AdmissionSession";
        private readonly IHttpContextAccessor _accessor;

        public AdmissionSessionService(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        public void Save(AdmissionSessionModel model)
        {
            var json = JsonSerializer.Serialize(model);
            _accessor.HttpContext.Session.SetString(Key, json);
        }

        public AdmissionSessionModel Load()
        {
            var json = _accessor.HttpContext.Session.GetString(Key);
            return string.IsNullOrEmpty(json)
                ? new AdmissionSessionModel()
                : JsonSerializer.Deserialize<AdmissionSessionModel>(json);
        }

        public void Clear() => _accessor.HttpContext.Session.Remove(Key);
    }
}
