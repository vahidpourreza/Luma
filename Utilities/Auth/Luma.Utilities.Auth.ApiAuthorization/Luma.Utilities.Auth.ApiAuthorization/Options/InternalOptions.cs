using Microsoft.Extensions.DependencyInjection;

namespace Luma.Utilities.Auth.ApiAuthorization.Options;
public sealed class InternalOptions
{
    /// <summary>
    /// If permission service needs any special behavior.
    /// </summary>

    // For internal resolution – consumer must register the provider here
    public Action<IServiceCollection>? InternalRegistration { get; set; }

}

