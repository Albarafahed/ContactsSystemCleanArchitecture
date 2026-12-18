using ContactsSystemWinForms.UI;
using Microsoft.Extensions.DependencyInjection;

namespace ContactsSystemWinForms;

public static class PresentationServiceCollectionExtensions
{
    /// <summary>Registers the root forms and the navigator. Dialog forms are created by <see cref="IFormNavigator"/>.</summary>
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddSingleton<IFormNavigator, FormNavigator>();
        services.AddTransient<frmLogin>();
        services.AddTransient<frmListContacts>();
        return services;
    }
}
