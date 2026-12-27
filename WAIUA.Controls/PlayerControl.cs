using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Navigation;
using WAIUA.Objects;

namespace WAIUA.Controls;

public partial class PlayerControl : UserControl
{
	public static readonly DependencyProperty PlayerProperty = DependencyProperty.Register("PlayerCell", typeof(Player), typeof(PlayerControl), new PropertyMetadata(new Player()));

	public Player PlayerCell
	{
		get
		{
			return (Player)GetValue(PlayerProperty);
		}
		set
		{
			SetValue(PlayerProperty, value);
		}
	}

	public PlayerControl()
	{
		InitializeComponent();
		AddHandler(InventoryControl.CloseButtonEvent, new RoutedEventHandler(ClosePopupEventHandlerMethod));
	}

	private void HandleLinkClick(object sender, RequestNavigateEventArgs e)
	{
		Process.Start(new ProcessStartInfo(((Hyperlink)sender).NavigateUri.ToString())
		{
			UseShellExecute = true
		});
		e.Handled = true;
	}

	private void ButtonUpHandler(object sender, MouseButtonEventArgs e)
	{
		Player player = (sender as FrameworkElement)?.DataContext as Player;
		if (player == null)
		{
			return;
		}
		if (player.IgnData?.Username == "----")
		{
			popup.Child = new InventoryControl(player.SkinData ?? new SkinData(), player.IdentityData?.Name ?? "");
		}
		else
		{
			popup.Child = new InventoryControl(player.SkinData ?? new SkinData(), player.IgnData?.Username ?? player.IdentityData?.Name ?? "");
		}
		popup.IsOpen = true;
		e.Handled = true;
	}

	private void ClosePopupEventHandlerMethod(object sender, RoutedEventArgs e)
	{
		popup.IsOpen = false;
		e.Handled = true;
	}
}
