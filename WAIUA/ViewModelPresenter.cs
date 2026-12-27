using System.Windows;
using System.Windows.Controls;
using Microsoft.Toolkit.Mvvm.DependencyInjection;

namespace WAIUA;

public class ViewModelPresenter : ContentControl
{
	public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(object), typeof(ViewModelPresenter), new PropertyMetadata(null, OnViewModelChanged));

	public object ViewModel
	{
		get
		{
			return GetValue(ViewModelProperty);
		}
		set
		{
			SetValue(ViewModelProperty, value);
		}
	}

	public ViewModelPresenter()
	{
		base.HorizontalContentAlignment = HorizontalAlignment.Stretch;
		base.VerticalContentAlignment = VerticalAlignment.Stretch;
	}

	private static void OnViewModelChanged(DependencyObject changedObject, DependencyPropertyChangedEventArgs args)
	{
		((ViewModelPresenter)changedObject).RefreshContentPresenter();
	}

	private void RefreshContentPresenter()
	{
		if (ViewModel == null)
		{
			base.Content = null;
			return;
		}
		FrameworkElement frameworkElement = Ioc.Default.GetRequiredService<IViewFactory>().ResolveView(ViewModel);
		if (frameworkElement != null)
		{
			frameworkElement.DataContext = ViewModel;
			base.Content = frameworkElement;
		}
		else
		{
			base.Content = null;
		}
	}
}
