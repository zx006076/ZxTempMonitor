using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Helpers;

namespace TempMonitor.Navigation
{
    public class NavigationItem
    {
        public string Title { get; set; }
        public Type ViewModelType { get; set; }
        public NavigationItem(string title, Type viewModelType)
        {
            if (!typeof(ViewModelBase).IsAssignableFrom(viewModelType))
            {
                throw new ArgumentException("必须是 ViewModelBase 类型");
            }

            Title = title;
            ViewModelType = viewModelType;
        }
    }
}
