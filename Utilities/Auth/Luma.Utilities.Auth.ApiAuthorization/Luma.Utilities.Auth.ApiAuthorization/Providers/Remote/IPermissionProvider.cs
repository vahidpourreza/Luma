using Luma.Utilities.Auth.ApiAuthorization.Models;

namespace Luma.Utilities.Auth.ApiAuthorization.Providers.Remote;

/// <summary>
/// برای این اینترفیس دو پیاده سازی در کتابخانه استفاده می شود.
/// یک پیاده سازی در سرویسی که اطلاعات دسترسی ها را در اختیار ما می گذارد.
/// یک پیاده سازی هم در همین فضای نام موجود است که بقیه سرویس از آن استفاده می کنند.
/// قرارداد بین هر دو  یکسان است ولی پیاده سازی برای نحوه دریافت لیست دسترسی یوزر در 
/// این دو حالت متفاوت است.
/// </summary>
public interface IPermissionProvider
{
    /// <summary>
    /// Loads permissions for a user (from remote service or local DB).
    /// Permissions are grouped per application.
    /// </summary>
    Task<IReadOnlyCollection<UserPermissionSet>> GetPermissionsAsync(string userId);
}



