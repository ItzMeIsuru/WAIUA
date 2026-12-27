using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using WAIUA.ViewModels;

namespace WAIUA.Views;

public partial class Match : UserControl
{
	public Match()
	{
		InitializeComponent();
		base.DataContextChanged += DataContextChangedHandler;
	}

	private void DataContextChangedHandler(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (!(e.NewValue is MatchViewModel matchViewModel))
		{
			return;
		}
		matchViewModel.GoHomeEvent += delegate
		{
			base.Dispatcher.Invoke(delegate
			{
				if (GoHome.Command.CanExecute(null))
				{
					GoHome.Command.Execute(null);
				}
			});
		};
	}
}
