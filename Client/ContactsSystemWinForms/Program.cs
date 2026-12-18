using ContactsSystemWinForms.UI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ContactsSystemWinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Show unexpected UI-thread exceptions instead of closing silently.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            MessageBox.Show($"Unexpected error:\n{e.Exception.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        // The backend (ContactSystemApi) listens on https://localhost:7023 by default.
        var baseAddress = new Uri(configuration["Api:BaseUrl"] ?? "https://localhost:7023/");

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);

        // One session for the whole app: tokens, current user, and serialized refresh.
        services.AddSingleton(_ => new SessionStore(baseAddress));
        services.AddTransient<AuthHandler>();

        services.AddHttpClient("Anonymous", c =>
        {
            c.BaseAddress = baseAddress;
            c.Timeout = TimeSpan.FromSeconds(15);
        });
        services.AddTransient(sp => new AuthApiClient(
            sp.GetRequiredService<IHttpClientFactory>().CreateClient("Anonymous"),
            sp.GetRequiredService<SessionStore>()));

        // Authenticated typed clients: each call carries the bearer token and refreshes it on 401.
        services.AddHttpClient<ContactsApiClient>(ConfigureApi(baseAddress))
            .AddHttpMessageHandler<AuthHandler>();
        services.AddHttpClient<CountriesApiClient>(ConfigureApi(baseAddress))
            .AddHttpMessageHandler<AuthHandler>();
        services.AddHttpClient<UsersApiClient>(ConfigureApi(baseAddress))
            .AddHttpMessageHandler<AuthHandler>();
        services.AddHttpClient<AuditApiClient>(ConfigureApi(baseAddress))
            .AddHttpMessageHandler<AuthHandler>();

        services.AddPresentation();

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        using (var login = provider.GetRequiredService<frmLogin>())
        {
            if (login.ShowDialog() != DialogResult.OK)
                return;
        }

        Application.Run(provider.GetRequiredService<frmListContacts>());

        // Revoke the refresh token on exit; bounded so a dead server cannot hang the close.
        try
        {
            Task.Run(() => provider.GetRequiredService<AuthApiClient>().LogoutAsync())
                .Wait(TimeSpan.FromSeconds(3));
        }
        catch (AggregateException)
        {
            // Logout is best effort.
        }
    }

    private static Action<HttpClient> ConfigureApi(Uri baseAddress) => c =>
    {
        c.BaseAddress = baseAddress;
        c.Timeout = TimeSpan.FromSeconds(15);
    };
}
