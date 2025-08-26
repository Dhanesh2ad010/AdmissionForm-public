using static AdmissionForm.Pages_Admission.CreateModel;

namespace AdmissionForm.Services
{
    public interface IAdmissionSessionService
    {
        void Save(AdmissionSessionModel model);
        AdmissionSessionModel Load();
        void Clear();
    }

}
