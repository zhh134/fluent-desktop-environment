using FDE.Core.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace FDE.ShellApp
{
    public class ShellLocator : Locator
    {
        public new static ShellLocator Instance => _Instance ?? (_Instance = new ShellLocator());
        private static ShellLocator _Instance;
        public ShellLocator() : base()
        {
            ServiceCollection _servicesCollections = new ServiceCollection();


            _services = _servicesCollections.BuildServiceProvider();
        }
    }
}
