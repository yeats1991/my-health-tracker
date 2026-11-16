using HealthTracker.Api.Contracts;
using HealthTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Api.Controllers;

/// <summary>
/// 個人資料。回診日不在這個資源改，請改 /api/appointments/next。
/// </summary>
[ApiController]
[Route("api/profile")]
public sealed class ProfileController : ControllerBase
{
    private readonly IProfileService _profiles;

    public ProfileController(IProfileService profiles)
    {
        _profiles = profiles;
    }

    [HttpGet]
    public ActionResult<ProfileDto> Get() => Ok(_profiles.Get());

    [HttpPut]
    public ActionResult<ProfileDto> Update(UpdateProfileRequest request) => Ok(_profiles.Update(request));
}
