using HealthTracker.Api.Contracts;

namespace HealthTracker.Api.Services;

/// <summary>讀寫姓名、性別、電話。回診日走 <see cref="IAppointmentService"/>。</summary>
public interface IProfileService
{
    ProfileDto Get();

    ProfileDto Update(UpdateProfileRequest request);
}
