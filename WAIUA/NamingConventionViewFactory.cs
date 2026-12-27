using System;
using System.Linq;
using System.Reflection;
using System.Windows;

namespace WAIUA;

public class NamingConventionViewFactory : IViewFactory
{
	public FrameworkElement? ResolveView(object viewModel)
	{
		string name = viewModel.GetType().Name;
		string viewName = (name.Contains("Page") ? name.Replace("PageViewModel", "View") : name.Replace("ViewModel", ""));
		TypeInfo typeInfo = typeof(App).Assembly.DefinedTypes.Where((TypeInfo x) => x.Name == viewName).FirstOrDefault();
		if (typeInfo == null)
		{
			return null;
		}
		return (FrameworkElement)Activator.CreateInstance(typeInfo);
	}
}
