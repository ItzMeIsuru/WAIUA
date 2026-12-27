using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using WAIUA.Objects;

namespace WAIUA.Controls;

public partial class InventoryControl : UserControl
{
	public static readonly DependencyProperty SkinDataProperty = DependencyProperty.Register("SkinDataObject", typeof(SkinData), typeof(InventoryControl), new PropertyMetadata(new SkinData()));

	public static readonly DependencyProperty UsernameProperty = DependencyProperty.Register("Username", typeof(string), typeof(InventoryControl), new PropertyMetadata(null));

	public static readonly DependencyProperty ZoomedImageProperty = DependencyProperty.Register("ZoomedImage", typeof(Uri), typeof(InventoryControl), new PropertyMetadata(null));

	public static readonly DependencyProperty ZoomedTitleProperty = DependencyProperty.Register("ZoomedTitle", typeof(string), typeof(InventoryControl), new PropertyMetadata(null));

	public static readonly RoutedEvent CloseButtonEvent;

	private InventoryEntryControl _lastSourceEntry;

	private int _animVersion;

	public SkinData SkinDataObject
	{
		get
		{
			return (SkinData)GetValue(SkinDataProperty);
		}
		set
		{
			SetValue(SkinDataProperty, value);
		}
	}

	public string Username
	{
		get
		{
			return (string)GetValue(UsernameProperty);
		}
		set
		{
			SetValue(UsernameProperty, value);
		}
	}

	public Uri ZoomedImage
	{
		get
		{
			return (Uri)GetValue(ZoomedImageProperty);
		}
		set
		{
			SetValue(ZoomedImageProperty, value);
		}
	}

	public string ZoomedTitle
	{
		get
		{
			return (string)GetValue(ZoomedTitleProperty);
		}
		set
		{
			SetValue(ZoomedTitleProperty, value);
		}
	}

	public event RoutedEventHandler CloseButton
	{
		add
		{
			AddHandler(CloseButtonEvent, value);
		}
		remove
		{
			RemoveHandler(CloseButtonEvent, value);
		}
	}

	public InventoryControl(SkinData skinData, string username)
	{
		InitializeComponent();
		SkinDataObject = skinData;
		Username = username;
	}

	private void CloseBtnClick(object sender, RoutedEventArgs e)
	{
		RaiseEvent(new RoutedEventArgs(CloseButtonEvent));
	}

	private void Entry_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (sender is InventoryEntryControl entry && entry.Image != null)
		{
			OpenZoom(entry);
			e.Handled = true;
		}
	}

	private void ZoomOverlay_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		CloseZoom();
		e.Handled = true;
	}

	private void ZoomCard_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void ZoomCloseBtnClick(object sender, RoutedEventArgs e)
	{
		CloseZoom();
		e.Handled = true;
	}

	private void ComputeOriginOffset(InventoryEntryControl entry, out double offsetX, out double offsetY, out double scale)
	{
		offsetX = 0;
		offsetY = 0;
		scale = 0.25;
		if (entry == null || ZoomOverlay.ActualWidth <= 0 || ZoomOverlay.ActualHeight <= 0)
		{
			return;
		}
		Point entryCenter = entry.TranslatePoint(new Point(entry.ActualWidth / 2.0, entry.ActualHeight / 2.0), ZoomOverlay);
		Point overlayCenter = new Point(ZoomOverlay.ActualWidth / 2.0, ZoomOverlay.ActualHeight / 2.0);
		offsetX = entryCenter.X - overlayCenter.X;
		offsetY = entryCenter.Y - overlayCenter.Y;
		if (ZoomCard.ActualWidth > 0 && ZoomCard.ActualHeight > 0)
		{
			double sx = entry.ActualWidth / ZoomCard.ActualWidth;
			double sy = entry.ActualHeight / ZoomCard.ActualHeight;
			scale = Math.Clamp(Math.Min(sx, sy), 0.15, 0.85);
		}
	}

	private void ResetAnimations()
	{
		ZoomOverlay.BeginAnimation(OpacityProperty, null);
		ZoomScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, null);
		ZoomScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, null);
		ZoomTranslate.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, null);
		ZoomTranslate.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, null);
	}

	private void OpenZoom(InventoryEntryControl entry)
	{
		_animVersion++;
		_lastSourceEntry = entry;
		ZoomedImage = entry.Image;
		ZoomedTitle = entry.TooltipName;

		ResetAnimations();
		ZoomOverlay.Opacity = 0;
		ZoomOverlay.IsHitTestVisible = true;
		ZoomOverlay.Visibility = Visibility.Visible;
		ZoomOverlay.UpdateLayout();

		ComputeOriginOffset(entry, out double startX, out double startY, out double startScale);

		TimeSpan duration = TimeSpan.FromMilliseconds(220);
		CubicEase ease = new CubicEase { EasingMode = EasingMode.EaseOut };

		ZoomScale.ScaleX = startScale;
		ZoomScale.ScaleY = startScale;
		ZoomTranslate.X = startX;
		ZoomTranslate.Y = startY;

		ZoomOverlay.BeginAnimation(OpacityProperty, new DoubleAnimation(0.0, 1.0, duration) { EasingFunction = ease });
		ZoomScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, new DoubleAnimation(startScale, 1.0, duration) { EasingFunction = ease });
		ZoomScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, new DoubleAnimation(startScale, 1.0, duration) { EasingFunction = ease });
		ZoomTranslate.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, new DoubleAnimation(startX, 0.0, duration) { EasingFunction = ease });
		ZoomTranslate.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, new DoubleAnimation(startY, 0.0, duration) { EasingFunction = ease });
	}

	private void CloseZoom()
	{
		if (ZoomOverlay.Visibility != Visibility.Visible)
		{
			return;
		}
		int version = ++_animVersion;
		ZoomOverlay.IsHitTestVisible = false;

		ComputeOriginOffset(_lastSourceEntry, out double targetX, out double targetY, out double targetScale);

		TimeSpan duration = TimeSpan.FromMilliseconds(180);
		CubicEase ease = new CubicEase { EasingMode = EasingMode.EaseIn };

		DoubleAnimation fadeOut = new DoubleAnimation(ZoomOverlay.Opacity, 0.0, duration) { EasingFunction = ease };
		fadeOut.Completed += delegate
		{
			if (version != _animVersion)
			{
				return;
			}
			ResetAnimations();
			ZoomOverlay.Opacity = 0;
			ZoomOverlay.Visibility = Visibility.Collapsed;
			ZoomedImage = null;
			ZoomedTitle = null;
			_lastSourceEntry = null;
		};

		ZoomOverlay.BeginAnimation(OpacityProperty, fadeOut);
		ZoomScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, new DoubleAnimation(ZoomScale.ScaleX, targetScale, duration) { EasingFunction = ease });
		ZoomScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, new DoubleAnimation(ZoomScale.ScaleY, targetScale, duration) { EasingFunction = ease });
		ZoomTranslate.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, new DoubleAnimation(ZoomTranslate.X, targetX, duration) { EasingFunction = ease });
		ZoomTranslate.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, new DoubleAnimation(ZoomTranslate.Y, targetY, duration) { EasingFunction = ease });
	}

	static InventoryControl()
	{
		CloseButtonEvent = EventManager.RegisterRoutedEvent("CloseButton", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(InventoryControl));
	}
}
