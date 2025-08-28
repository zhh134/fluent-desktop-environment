using FDE.Core.DependencyInjection;
using FDE.Core.Models.ViewModels;
using FDE.Core.WinUI.Views;


namespace FDE.ShellApp.Controls.Base
{
    public class ShellDialogBase<TViewModel> : AppPageBase<TViewModel>
         where TViewModel : class, IViewModel
    {
        public ShellDialogBase() : base()
        {
            Locator = ShellLocator.Instance;
        }
    }
}
