using HealthTracker.Api.Contracts;
using HealthTracker.Api.Infrastructure;
using HealthTracker.Api.Models;
using HealthTracker.Api.Repositories;

namespace HealthTracker.Api.Services;

internal sealed class ProfileService : IProfileService
{
    private readonly IPatientRepository _patients;
    private readonly IAppointmentService _appointments;

    public ProfileService(IPatientRepository patients, IAppointmentService appointments)
    {
        _patients = patients;
        _appointments = appointments;
    }

    public ProfileDto Get() => Map(_patients.Get(), _appointments.GetNext());

    public ProfileDto Update(UpdateProfileRequest request)
    {
        var name = request.Name?.Trim() ?? string.Empty;
        var phone = request.Phone?.Trim() ?? string.Empty;
        if (name.Length == 0 || name.Length > 40)
        {
            throw new AppException(AppErrorKind.BadRequest, "姓名要有 1 到 40 個字。");
        }

        if (phone.Length > 20)
        {
            throw new AppException(AppErrorKind.BadRequest, "電話最長 20 個字。");
        }

        if (!GenderText.TryParse(request.Gender, out var gender))
        {
            throw new AppException(AppErrorKind.BadRequest, "性別只接受：男、女、未填。");
        }

        _patients.UpdatePersonal(name, gender, phone);
        return Get();
    }

    internal static ProfileDto Map(PatientProfile profile, AppointmentDto appointment) => new(
        profile.Name,
        GenderText.ToText(profile.Gender),
        profile.Phone,
        appointment.NextVisitDate,
        appointment.NextBloodDrawDate);
}
