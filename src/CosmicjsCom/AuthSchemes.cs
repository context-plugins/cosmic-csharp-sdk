using CosmicjsCom.Core;
using CosmicjsCom.Core.Authentication;
using CosmicjsCom.Core.Authentication.ApiKey;
using CosmicjsCom.Core.Authentication.Bearer;

namespace CosmicjsCom;

internal sealed class AuthSchemes
{
    public IAuthScheme ReadKey { get; }
    public IAuthScheme WriteKey { get; }

    public AuthSchemes(CosmicjsComClientOptions options)
    {
        ReadKey =
            ApiKeyQueryScheme.Create(
                "ReadKey",
                "read_key",
                options.ReadKeyProvider,
                options.ReadKey ?? EnvironmentVariables.Get("COSMICJS_COM_READ_KEY"));
        WriteKey =
            BearerAuthScheme.Create(
                "WriteKey",
                options.WriteKeyProvider,
                options.WriteKey ?? EnvironmentVariables.Get("COSMICJS_COM_WRITE_KEY"));
    }
}
