using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Navigation;

namespace WAIUA.Views;

public partial class Info : UserControl
{
	public Info()
	{
		InitializeComponent();
	}

	private void HandleLinkClickAsync(object sender, RequestNavigateEventArgs e)
	{
		Process.Start(new ProcessStartInfo(((Hyperlink)sender).NavigateUri.ToString())
		{
			UseShellExecute = true
		});
		e.Handled = true;
	}

	private void ImageClickAsync(object sender, RoutedEventArgs e)
	{
		Process.Start(new ProcessStartInfo(((Button)sender).Tag.ToString())
		{
			UseShellExecute = true
		});
		e.Handled = true;
	}
}
