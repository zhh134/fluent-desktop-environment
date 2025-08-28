using FDE.Core.Models.ViewModels;
using FDE.Core.WinUI.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FDE.ShellApp.Controls.Base
{
    public class ShellControlBase<TViewModel> : ControlBase<TViewModel>
        where TViewModel : class, IViewModel
    {
        public ShellControlBase() : base()
        {
            Locator = ShellLocator.Instance;
        }
    }
}
