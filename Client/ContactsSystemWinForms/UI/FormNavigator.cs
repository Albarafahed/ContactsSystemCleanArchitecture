using Microsoft.Extensions.DependencyInjection;

namespace ContactsSystemWinForms.UI;

/// <summary>Opens child forms as modal dialogs, resolving their dependencies from DI.</summary>
public interface IFormNavigator
{
    DialogResult ShowDialog<TForm>(params object[] args) where TForm : Form;
}

public sealed class FormNavigator(IServiceProvider services) : IFormNavigator
{
    public DialogResult ShowDialog<TForm>(params object[] args) where TForm : Form
    {
        using var form = (TForm)ActivatorUtilities.CreateInstance(services, typeof(TForm), args);
        return form.ShowDialog();
    }
}
