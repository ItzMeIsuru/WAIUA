using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using FontAwesome6.Fonts;
using WAIUA.Properties;
using WAIUA.ViewModels;

namespace WAIUA.Views;

public partial class Home : UserControl
{
	public static ImageAwesome ValorantStatus;

	public static ImageAwesome AccountStatus;

	public static ImageAwesome MatchStatus;

	private readonly DispatcherTimer _gameTimer = new DispatcherTimer();

	private readonly Random _rand = new Random();

	private readonly List<Ellipse> _removeThis = new List<Ellipse>();

	private int _currentRate;

	private int _health = 350;

	private int _posX;

	private int _posY;

	private int _score;

	private int _spawnRate = 60;

	public Home()
	{
		InitializeComponent();
		base.DataContextChanged += DataContextChangedHandler;
		_gameTimer.Tick += GameLoop;
		_gameTimer.Interval = TimeSpan.FromMilliseconds(20.0);
		ValorantStatus = ValorantStatusView;
		AccountStatus = AccountStatusView;
		MatchStatus = MatchStatusView;
	}

	private void DataContextChangedHandler(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (!(e.NewValue is HomeViewModel homeViewModel))
		{
			return;
		}
		homeViewModel.GoMatchEvent += delegate
		{
			base.Dispatcher.Invoke(delegate
			{
				if (GoMatch.Command.CanExecute(null))
				{
					GoMatch.Command.Execute(null);
				}
			});
		};
	}

	private void GameLoop(object sender, EventArgs e)
	{
		txtScore.Content = _score;
		txtLastScore.Content = WAIUA.Properties.Settings.Default.AimScore;
		_currentRate -= 2;
		if (_currentRate < 1)
		{
			_currentRate = _spawnRate;
			_posX = _rand.Next(15, (int)MyCanvas.ActualWidth - 15);
			_posY = _rand.Next(50, (int)MyCanvas.ActualHeight - 15);
			Ellipse element = new Ellipse
			{
				Tag = "circle",
				Height = 5.0,
				Width = 5.0,
				Fill = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 70, 84))
			};
			Canvas.SetLeft(element, _posX);
			Canvas.SetTop(element, _posY);
			MyCanvas.Children.Add(element);
		}
		foreach (Ellipse item in MyCanvas.Children.OfType<Ellipse>())
		{
			item.RenderTransformOrigin = new Point(0.5, 0.5);
			item.Height += 0.6;
			item.Width += 0.6;
			if (item.Width > 70.0)
			{
				_removeThis.Add(item);
				_health -= 15;
			}
		}
		if (_health > 1)
		{
			healthBar.Width = _health;
		}
		else
		{
			GameOverFunction();
		}
		foreach (Ellipse removeThi in _removeThis)
		{
			MyCanvas.Children.Remove(removeThi);
		}
		int score = _score;
		int spawnRate = ((score < 50) ? ((score < 20) ? ((score >= 5) ? 50 : 60) : ((score >= 35) ? 30 : 40)) : ((score >= 65) ? _spawnRate : 20));
		_spawnRate = spawnRate;
	}

	private void ClickOnCanvas(object sender, MouseButtonEventArgs e)
	{
		if (!(e.OriginalSource is Ellipse))
		{
			_health -= 10;
			return;
		}
		Ellipse element = (Ellipse)e.OriginalSource;
		MyCanvas.Children.Remove(element);
		_score++;
	}

	private void GameOverFunction()
	{
		_gameTimer.Stop();
		foreach (Ellipse item in MyCanvas.Children.OfType<Ellipse>())
		{
			_removeThis.Add(item);
		}
		foreach (Ellipse removeThi in _removeThis)
		{
			MyCanvas.Children.Remove(removeThi);
		}
		_spawnRate = 60;
		WAIUA.Properties.Settings.Default.AimScore = _score;
		WAIUA.Properties.Settings.Default.Save();
		_score = 0;
		_currentRate = 5;
		_health = 350;
		_removeThis.Clear();
		TrainerWindow.Visibility = Visibility.Collapsed;
		Grid.RowDefinitions[1].Height = GridLength.Auto;
		Grid.RowDefinitions[0].Height = new GridLength(0.5, GridUnitType.Star);
		TrainerDialog.Visibility = Visibility.Visible;
	}

	private void StartAimTrainerButton(object sender, RoutedEventArgs e)
	{
		_gameTimer.Start();
		_currentRate = _spawnRate;
		TrainerWindow.Visibility = Visibility.Visible;
		Grid.RowDefinitions[0].Height = GridLength.Auto;
		Grid.RowDefinitions[1].Height = new GridLength(0.5, GridUnitType.Star);
		TrainerDialog.Visibility = Visibility.Collapsed;
	}

}
