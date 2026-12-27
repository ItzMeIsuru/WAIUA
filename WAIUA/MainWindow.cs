using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using Microsoft.Toolkit.Mvvm.DependencyInjection;
using WAIUA.ViewModels;

namespace WAIUA;

public partial class MainWindow : Window
{
	public MainWindow()
	{
		InitializeComponent();
		base.DataContext = Ioc.Default.GetRequiredService<MainViewModel>();
		((App)Application.Current).WindowPlace.Register(this);
	}
}
