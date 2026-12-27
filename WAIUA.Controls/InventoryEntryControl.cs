using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace WAIUA.Controls;

public partial class InventoryEntryControl : UserControl
{
	public static readonly DependencyProperty TooltipNameProperty = DependencyProperty.Register("TooltipName", typeof(string), typeof(InventoryEntryControl), new PropertyMetadata(null));

	public static readonly DependencyProperty ImageProperty = DependencyProperty.Register("Image", typeof(Uri), typeof(InventoryEntryControl), new PropertyMetadata(null));

	public Uri Image
	{
		get
		{
			return (Uri)GetValue(ImageProperty);
		}
		set
		{
			SetValue(ImageProperty, value);
		}
	}

	public string TooltipName
	{
		get
		{
			return (string)GetValue(TooltipNameProperty);
		}
		set
		{
			SetValue(TooltipNameProperty, value);
		}
	}

	public InventoryEntryControl()
	{
		InitializeComponent();
	}
}
