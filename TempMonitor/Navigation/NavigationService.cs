using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Helpers;

namespace TempMonitor.Navigation
{
    public class NavigationService : IDisposable
    {
        private readonly IServiceScopeFactory _scopeFactory;

        //当前作用域 用于管理页面VM的生命周期
        private IServiceScope? _currentScope;

        public ViewModelBase? CurrentViewModel { get; private set; }

        public NavigationService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public void NavigateTo(Type viewModelType) 
        {
            // 释放之前页面的 Scope
            _currentScope?.Dispose();
            _currentScope = null;
            CurrentViewModel = null;

            var scope = _scopeFactory.CreateScope();

            try
            {
                // 从当前 Scope 解析页面 VM
                var vm = (ViewModelBase)scope.ServiceProvider
                    .GetRequiredService(viewModelType);

                _currentScope = scope;
                CurrentViewModel = vm;
            }
            catch
            {
                scope.Dispose();
                throw;
            }
        }

        public void Dispose()
        {
            _currentScope?.Dispose();
            _currentScope = null;
            CurrentViewModel = null;
        }
    }
}
