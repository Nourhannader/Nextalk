using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;

public static class FirebaseExtensions
{
    [Obsolete]
    public static IServiceCollection AddFirebase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var configuredPath = configuration["Firebase:CredentialsPath"];

        var credentialsPath = Path.IsPathRooted(configuredPath ?? "")
            ? configuredPath
            : Path.Combine(
                AppContext.BaseDirectory,
                configuredPath ?? "");

        credentialsPath = Path.GetFullPath(credentialsPath);

        if (!File.Exists(credentialsPath))
            throw new FileNotFoundException(
                "Firebase credentials file not found.",credentialsPath);

        if (FirebaseApp.DefaultInstance == null)
        {
            FirebaseApp.Create(new AppOptions
            {
                Credential = GoogleCredential
                    .FromFile(credentialsPath)
            });
        }

        return services;
    }
}
