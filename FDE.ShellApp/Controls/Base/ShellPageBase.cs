using FDE.Core.Models.ViewModels;
using FDE.Core.WinUI.Views;
namespace FDE.ShellApp.Controls.Base
{
    public class ShellPageBase<TViewModel> : AppPageBase<TViewModel>
        where TViewModel : class, IViewModel
    {
        public ShellPageBase() : base()
        {
            Locator = ShellLocator.Instance;
        }
    }
}
