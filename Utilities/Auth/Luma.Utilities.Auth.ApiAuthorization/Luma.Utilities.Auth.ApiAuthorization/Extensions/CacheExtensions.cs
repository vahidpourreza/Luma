namespace Luma.Utilities.Auth.ApiAuthorization.Extensions;

public static class CacheExtensions
{
    public static string ToBase64Encode(this string plainText) => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(plainText));
    
    
}
