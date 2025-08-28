using Microsoft.Extensions.DependencyInjection;
using System;

namespace FDE.Core.DependencyInjection
{
    public class Locator
    {
        public static Locator Instance => _Instance ?? (_Instance = new Locator());
        private static Locator _Instance;

        public IServiceProvider _services;

        public T GetService<T>()
            where T : class
        {
            if (_services.GetService(typeof(T)) is not T service)
            {
                throw new Exception($"{typeof(T)} needs to be regiestered in ConfigureServices.");
            }

            return service;
        }

        public Locator()
        {
            var _servicesCollection = new ServiceCollection();

            _services = _servicesCollection.BuildServiceProvider();

        }

    }
}
