using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Threading;
using Microsoft.Toolkit.Mvvm.ComponentModel;
using Microsoft.Toolkit.Mvvm.ComponentModel.__Internals;
using Microsoft.Toolkit.Mvvm.Input;
using WAIUA.Helpers;
using WAIUA.Objects;

namespace WAIUA.ViewModels;

public class MatchViewModel : ObservableObject
{
	public delegate void EventAction();

	[ObservableProperty]
	private int _countdownTime = 80;

	[ObservableProperty]
	private DispatcherTimer _countTimer;

	[ObservableProperty]
	private List<Player> _leftPlayerList;

	[ObservableProperty]
	private MatchDetails _match;

	[ObservableProperty]
	private LoadingOverlay _overlay;

	[ObservableProperty]
	private string _refreshTime = "-";

	private int _resettime = 80;

	[ObservableProperty]
	private List<Player> _rightPlayerList;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	private RelayCommand? passiveLoadAsyncCommand;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	private AsyncRelayCommand? passiveLoadCheckCommand;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	private RelayCommand? stopPassiveLoadAsyncCommand;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	private AsyncRelayCommand? getMatchInfoCommand;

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
	public IAsyncRelayCommand GetMatchInfoCommand => getMatchInfoCommand ?? (getMatchInfoCommand = new AsyncRelayCommand(GetMatchInfoAsync));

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
	public List<Player> LeftPlayerList
	{
		get
		{
			return _leftPlayerList;
		}
		set
		{
			if (!EqualityComparer<List<Player>>.Default.Equals(_leftPlayerList, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangedOrChangingArgs.LeftPlayerListPropertyChangingEventArgs);
				_leftPlayerList = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.LeftPlayerListPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public MatchDetails Match
	{
		get
		{
			return _match;
		}
		set
		{
			if (!EqualityComparer<MatchDetails>.Default.Equals(_match, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangedOrChangingArgs.MatchPropertyChangingEventArgs);
				_match = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.MatchPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public LoadingOverlay Overlay
	{
		get
		{
			return _overlay;
		}
		set
		{
			if (!EqualityComparer<LoadingOverlay>.Default.Equals(_overlay, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangedOrChangingArgs.OverlayPropertyChangingEventArgs);
				_overlay = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.OverlayPropertyChangedEventArgs);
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

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public List<Player> RightPlayerList
	{
		get
		{
			return _rightPlayerList;
		}
		set
		{
			if (!EqualityComparer<List<Player>>.Default.Equals(_rightPlayerList, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangedOrChangingArgs.RightPlayerListPropertyChangingEventArgs);
				_rightPlayerList = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.RightPlayerListPropertyChangedEventArgs);
			}
		}
	}

	public event EventAction GoHomeEvent;

	public MatchViewModel()
	{
		_countTimer = new DispatcherTimer();
		_countTimer.Tick += UpdateTimersAsync;
		_countTimer.Interval = new TimeSpan(0, 0, 1);
		Match = new MatchDetails();
		Overlay = new LoadingOverlay
		{
			Header = "Loading",
			Content = "Getting Match Details",
			IsBusy = false
		};
		LeftPlayerList = new List<Player>();
		RightPlayerList = new List<Player>();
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
			await GetMatchInfoAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	[ICommand]
	private void StopPassiveLoadAsync()
	{
		CountTimer?.Stop();
		RefreshTime = "-";
	}

	private async void UpdateTimersAsync(object sender, EventArgs e)
	{
		RefreshTime = CountdownTime + "s";
		if (CountdownTime <= 0)
		{
			CountdownTime = _resettime;
			await GetMatchInfoAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		CountdownTime--;
	}

	[ICommand]
	private async Task GetMatchInfoAsync()
	{
		Overlay = new LoadingOverlay
		{
			IsBusy = true,
			Header = "Loading",
			Progress = 0
		};
		try
		{
			LiveMatch newLiveMatch = new LiveMatch();
			if (await LiveMatch.LiveMatchChecksAsync().ConfigureAwait(continueOnCapturedContext: false))
			{
				new List<Player>();
				Overlay.Content = "Getting Player Details";
				List<Player> list = await newLiveMatch.LiveMatchOutputAsync(UpdatePercentage).ConfigureAwait(continueOnCapturedContext: false);
				if (newLiveMatch.Status == "PREGAME")
				{
					_resettime = 15;
					CountdownTime = 15;
				}
				else
				{
					_resettime = 120;
					CountdownTime = 120;
				}
				if (newLiveMatch.QueueId == "deathmatch" || list.Count > 10)
				{
					int count = list.Count / 2;
					LeftPlayerList = list.Take(count).ToList();
					RightPlayerList = list.Skip(count).ToList();
				}
				else
				{
					LeftPlayerList.Clear();
					RightPlayerList.Clear();
					foreach (Player item in list)
					{
						string teamId = item.TeamId;
						if (!(teamId == "Blue"))
						{
							if (teamId == "Red")
							{
								RightPlayerList.Add(item);
							}
						}
						else
						{
							LeftPlayerList.Add(item);
						}
					}
					LeftPlayerList = LeftPlayerList.ToList();
					RightPlayerList = RightPlayerList.ToList();
				}
				list.Clear();
				if (newLiveMatch.MatchInfo != null)
				{
					Match = newLiveMatch.MatchInfo;
				}
				UpdateStats();
				Overlay.IsBusy = false;
			}
			else
			{
				CountTimer?.Stop();
				this.GoHomeEvent?.Invoke();
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			Overlay.IsBusy = false;
		}
		GC.Collect();
	}

	private async void UpdateStats()
	{
		List<Player> list = LeftPlayerList.Concat(RightPlayerList).ToList();
		await Task.WhenAll(list.Select(async delegate(Player player)
		{
			try
			{
				if (player?.PlayerUiData != null && player.PlayerUiData.Puuid != Guid.Empty)
				{
					player.MatchHistoryData = await LiveMatch.GetMatchHistoryAsync(player.PlayerUiData.Puuid).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch
			{
			}
		})).ConfigureAwait(continueOnCapturedContext: false);
	}

	private void UpdatePercentage(int percentage)
	{
		Overlay.Progress = percentage;
	}
}
