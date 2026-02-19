namespace Luma.Utilities.Auth.ApiAuthorization.Models;

/// <summary>
/// کلاسی برای دریافت مجموعه مجوزهای کاربر
/// این کلاس شامل نام برنامه و لیست مجوزهای کاربر در آن برنامه است
/// </summary>
public class UserPermissionSet
{
    /// <summary>
    /// نام برنامه/اپلیکیشن مربوط به مجوزها
    /// </summary>
    public string Application { get; set; } = string.Empty;

    /// <summary>
    /// لیست مجوزهای کاربر برای برنامه مشخص شده
    /// </summary>
    public List<string> Permissions { get; set; } = new();
}