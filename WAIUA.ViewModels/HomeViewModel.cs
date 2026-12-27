using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using FontAwesome6;
using Microsoft.Toolkit.Mvvm.ComponentModel;
using Microsoft.Toolkit.Mvvm.ComponentModel.__Internals;
using Microsoft.Toolkit.Mvvm.Input;
using WAIUA.Helpers;
using WAIUA.Objects;
using WAIUA.Views;

namespace WAIUA.ViewModels;

public class HomeViewModel : ObservableObject
{
	public delegate void EventAction();

	[ObservableProperty]
	private int _countdownTime = 20;

	[ObservableProperty]
	private DispatcherTimer _countTimer;

	private int _cycle = 3;

	[ObservableProperty]
	private List<Player> _playerList;

	[ObservableProperty]
	private string _refreshTime = "-";

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	private AsyncRelayCommand? loadNowCommand;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	private RelayCommand? passiveLoadAsyncCommand;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	private AsyncRelayCommand? passiveLoadCheckCommand;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	private RelayCommand? stopPassiveLoadAsyncCommand;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	private AsyncRelayCommand<bool>? updateChecksCommand;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	private AsyncRelayCommand? getPartyPlayerInfoCommand;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand LoadNowCommand => loadNowCommand ?? (loadNowCommand = new AsyncRelayCommand(LoadNowAsync));

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public IRelayCommand PassiveLoadAsyncCommand => passiveLoadAsyncCommand ?? (passiveLoadAsyncCommand = new RelayCommand(PassiveLoadAsync));

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand PassiveLoadCheckCommand => passiveLoadCheckCommand ?? (passiveLoadCheckCommand = new AsyncRelayCommand(PassiveLoadCheckAsync));

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public IRelayCommand StopPassiveLoadAsyncCommand => stopPassiveLoadAsyncCommand ?? (stopPassiveLoadAsyncCommand = new RelayCommand(StopPassiveLoadAsync));

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<bool> UpdateChecksCommand => updateChecksCommand ?? (updateChecksCommand = new AsyncRelayCommand<bool>(UpdateChecksAsync));

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand GetPartyPlayerInfoCommand => getPartyPlayerInfoCommand ?? (getPartyPlayerInfoCommand = new AsyncRelayCommand(GetPartyPlayerInfoAsync));

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public int CountdownTime
	{
		get
		{
			return _countdownTime;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_countdownTime, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangedOrChangingArgs.CountdownTimePropertyChangingEventArgs);
				_countdownTime = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.CountdownTimePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public DispatcherTimer CountTimer
	{
		get
		{
			return _countTimer;
		}
		set
		{
			if (!EqualityComparer<DispatcherTimer>.Default.Equals(_countTimer, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangedOrChangingArgs.CountTimerPropertyChangingEventArgs);
				_countTimer = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.CountTimerPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public List<Player> PlayerList
	{
		get
		{
			return _playerList;
		}
		set
		{
			if (!EqualityComparer<List<Player>>.Default.Equals(_playerList, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangedOrChangingArgs.PlayerListPropertyChangingEventArgs);
				_playerList = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.PlayerListPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string RefreshTime
	{
		get
		{
			return _refreshTime;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_refreshTime, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangedOrChangingArgs.RefreshTimePropertyChangingEventArgs);
				_refreshTime = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.RefreshTimePropertyChangedEventArgs);
			}
		}
	}

	public event EventAction GoMatchEvent;

	public HomeViewModel()
	{
		_countTimer = new DispatcherTimer();
		_countTimer.Tick += UpdateTimersAsync;
		_countTimer.Interval = new TimeSpan(0, 0, 1);
	}

	[ICommand]
	private async Task LoadNowAsync()
	{
		CountdownTime = 20;
		await UpdateChecksAsync(forcePartyUpdate: true).ConfigureAwait(continueOnCapturedContext: false);
	}

	[ICommand]
	private void PassiveLoadAsync()
	{
		if (!_countTimer.IsEnabled)
		{
			_countTimer.Start();
		}
	}

	[ICommand]
	private async Task PassiveLoadCheckAsync()
	{
		if (!_countTimer.IsEnabled)
		{
			_countTimer.Start();
			await UpdateChecksAsync(forcePartyUpdate: true).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	[ICommand]
	private void StopPassiveLoadAsync()
	{
		_countTimer.Stop();
		RefreshTime = "-";
	}

	private async void UpdateTimersAsync(object sender, EventArgs e)
	{
		RefreshTime = CountdownTime + "s";
		if (CountdownTime == 0)
		{
			CountdownTime = 15;
			await UpdateChecksAsync(forcePartyUpdate: false).ConfigureAwait(continueOnCapturedContext: false);
		}
		CountdownTime--;
	}

	[ICommand]
	private async Task UpdateChecksAsync(bool forcePartyUpdate)
	{
		Application.Current.Dispatcher.Invoke(delegate
		{
			Home.ValorantStatus.Icon = EFontAwesomeIcon.Solid_Question;
			Home.ValorantStatus.Foreground = new SolidColorBrush(Color.FromRgb(0, 126, 249));
			Home.AccountStatus.Icon = EFontAwesomeIcon.Solid_Question;
			Home.AccountStatus.Foreground = new SolidColorBrush(Color.FromRgb(0, 126, 249));
			Home.MatchStatus.Icon = EFontAwesomeIcon.Solid_Question;
			Home.MatchStatus.Foreground = new SolidColorBrush(Color.FromRgb(0, 126, 249));
		});
		if (await Checks.CheckLocalAsync().ConfigureAwait(continueOnCapturedContext: false))
		{
			Application.Current.Dispatcher.Invoke(delegate
			{
				Home.ValorantStatus.Icon = EFontAwesomeIcon.Solid_Check;
				Home.ValorantStatus.Foreground = new SolidColorBrush(Color.FromRgb(50, 226, 178));
			});
			if (await Checks.CheckLoginAsync().ConfigureAwait(continueOnCapturedContext: false))
			{
				Application.Current.Dispatcher.Invoke(delegate
				{
					Home.AccountStatus.Icon = EFontAwesomeIcon.Solid_Check;
					Home.AccountStatus.Foreground = new SolidColorBrush(Color.FromRgb(50, 226, 178));
				});
				if (await Checks.CheckMatchAsync().ConfigureAwait(continueOnCapturedContext: false))
				{
					Application.Current.Dispatcher.Invoke(delegate
					{
						Home.MatchStatus.Icon = EFontAwesomeIcon.Solid_Check;
						Home.MatchStatus.Foreground = new SolidColorBrush(Color.FromRgb(50, 226, 178));
					});
					CountTimer?.Stop();
					this.GoMatchEvent?.Invoke();
					return;
				}
				Application.Current.Dispatcher.Invoke(delegate
				{
					Home.MatchStatus.Icon = EFontAwesomeIcon.Solid_Xmark;
					Home.MatchStatus.Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 70, 84));
				});
				if (forcePartyUpdate)
				{
					_cycle++;
					await GetPartyPlayerInfoAsync().ConfigureAwait(continueOnCapturedContext: false);
					return;
				}
				if (_cycle == 0)
				{
					await GetPartyPlayerInfoAsync().ConfigureAwait(continueOnCapturedContext: false);
					_cycle = 3;
				}
				_cycle--;
				return;
			}
			await Login.LocalLoginAsync().ConfigureAwait(continueOnCapturedContext: false);
			await Login.LocalRegionAsync().ConfigureAwait(continueOnCapturedContext: false);
			if (await Checks.CheckLoginAsync().ConfigureAwait(continueOnCapturedContext: false))
			{
				Application.Current.Dispatcher.Invoke(delegate
				{
					Home.AccountStatus.Icon = EFontAwesomeIcon.Solid_Check;
					Home.AccountStatus.Foreground = new SolidColorBrush(Color.FromRgb(50, 226, 178));
				});
				if (await Checks.CheckMatchAsync().ConfigureAwait(continueOnCapturedContext: false))
				{
					Application.Current.Dispatcher.Invoke(delegate
					{
						Home.MatchStatus.Icon = EFontAwesomeIcon.Solid_Check;
						Home.MatchStatus.Foreground = new SolidColorBrush(Color.FromRgb(50, 226, 178));
					});
					CountTimer?.Stop();
					this.GoMatchEvent?.Invoke();
					return;
				}
				Application.Current.Dispatcher.Invoke(delegate
				{
					Home.MatchStatus.Icon = EFontAwesomeIcon.Solid_Xmark;
					Home.MatchStatus.Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 70, 84));
				});
				if (forcePartyUpdate)
				{
					_cycle++;
					await GetPartyPlayerInfoAsync().ConfigureAwait(continueOnCapturedContext: false);
					return;
				}
				if (_cycle == 0)
				{
					await GetPartyPlayerInfoAsync().ConfigureAwait(continueOnCapturedContext: false);
					_cycle = 3;
				}
				_cycle--;
			}
			else
			{
				Application.Current.Dispatcher.Invoke(delegate
				{
					Home.AccountStatus.Icon = EFontAwesomeIcon.Solid_Xmark;
					Home.AccountStatus.Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 70, 84));
					Home.MatchStatus.Icon = EFontAwesomeIcon.Solid_Xmark;
					Home.MatchStatus.Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 70, 84));
				});
			}
		}
		else
		{
			Application.Current.Dispatcher.Invoke(delegate
			{
				Home.ValorantStatus.Icon = EFontAwesomeIcon.Solid_Xmark;
				Home.ValorantStatus.Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 70, 84));
				Home.AccountStatus.Icon = EFontAwesomeIcon.Solid_Xmark;
				Home.AccountStatus.Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 70, 84));
				Home.MatchStatus.Icon = EFontAwesomeIcon.Solid_Xmark;
				Home.MatchStatus.Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 70, 84));
			});
		}
	}

	[ICommand]
	private async Task GetPartyPlayerInfoAsync()
	{
		_ = 1;
		try
		{
			LiveMatch newLiveMatch = new LiveMatch();
			if (await newLiveMatch.CheckAndSetPartyIdAsync().ConfigureAwait(continueOnCapturedContext: false))
			{
				PlayerList = await newLiveMatch.PartyOutputAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception)
		{
		}
		GC.Collect();
	}
}
