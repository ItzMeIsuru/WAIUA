using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using WAIUA.Objects;

namespace WAIUA.Controls;

public partial class OverlayControl : UserControl
{
	public static readonly DependencyProperty OverlayProperty = DependencyProperty.Register("Overlay", typeof(LoadingOverlay), typeof(OverlayControl), new PropertyMetadata(new LoadingOverlay()));

	public LoadingOverlay Overlay
	{
		get
		{
			return (LoadingOverlay)GetValue(OverlayProperty);
		}
		set
		{
			SetValue(OverlayProperty, value);
		}
	}

	public OverlayControl()
	{
		InitializeComponent();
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
