using FDE.Core.DependencyInjection;
using FDE.Core.Models.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FDE.Core.WinUI.Views
{
    public abstract class ControlBase<TViewModel> : Control
    where TViewModel : class, IViewModel
    {
        public static readonly DependencyProperty ViewModelProperty =
            DependencyProperty.Register(nameof(ViewModel), typeof(TViewModel), typeof(TViewModel),
                                        new PropertyMetadata(default));

        public TViewModel ViewModel
        {
            get => (TViewModel)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        public static readonly DependencyProperty LocatorProperty =
            DependencyProperty.Register(nameof(Locator), typeof(Locator), typeof(Locator),
                                        new PropertyMetadata(Locator.Instance));
        public Locator Locator
        {
            get => (Locator)GetValue(LocatorProperty);
            set => SetValue(LocatorProperty, value);
        }

        protected ControlBase()
        {
            ViewModel = Locator.GetService<TViewModel>();
            DataContext = ViewModel;
        }
    }
}
