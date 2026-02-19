namespace Luma.Utilities.Auth.ApiAuthorization.Models;

/// <summary>
/// کلاسی برای نمایش تصمیم‌گیری‌های چک کردن دسترسی
/// این کلاس نشان می‌دهد که یک درخواست مجاز است یا رد شده
/// </summary>
public sealed class Decision
{
    /// <summary>
    /// مشخص می‌کند که آیا دسترسی مجاز است یا خیر
    /// </summary>
    public bool Allowed { get; }

    /// <summary>
    /// دلیل تصمیم‌گیری (برای موارد رد دسترسی مفید است)
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// قاعده‌ای که این تصمیم بر اساس آن گرفته شده
    /// </summary>
    public string RuleId { get; }

    private Decision(bool allowed, string reason = "", string ruleId = "")
    {
        Allowed = allowed;
        Reason = reason;
        RuleId = ruleId;
    }

    /// <summary>
    /// ایجاد یک تصمیم مجاز
    /// </summary>
    /// <param name="reason">دلیل مجاز بودن</param>
    /// <param name="ruleId">قاعده</param>
    /// <returns>instance از Decision با وضعیت مجاز</returns>
    public static Decision Allow(string reason = "", string ruleId = "")
        => new(true, reason, ruleId);

    /// <summary>
    /// ایجاد یک تصمیم رد شده
    /// </summary>
    /// <param name="reason">دلیل رد شدن</param>
    /// <param name="ruleId">قاعده</param>
    /// <returns>instance از Decision با وضعیت رد شده</returns>
    public static Decision Deny(string reason = "", string ruleId = "")
        => new(false, reason, ruleId);
}

