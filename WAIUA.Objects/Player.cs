using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Toolkit.Mvvm.ComponentModel;
using Microsoft.Toolkit.Mvvm.ComponentModel.__Internals;

namespace WAIUA.Objects;

[INotifyPropertyChanged]
public class Player : INotifyPropertyChanged
{
	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	private interface ITaskNotifier<TTask> where TTask : Task
	{
		TTask? Task { get; set; }
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected sealed class TaskNotifier : ITaskNotifier<Task>
	{
		private Task? task;

		Task? ITaskNotifier<Task>.Task
		{
			get
			{
				return task;
			}
			set
			{
				task = value;
			}
		}

		internal TaskNotifier()
		{
		}

		public static implicit operator Task?(TaskNotifier? notifier)
		{
			return notifier?.task;
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected sealed class TaskNotifier<T> : ITaskNotifier<Task<T>>
	{
		private Task<T>? task;

		Task<T>? ITaskNotifier<Task<T>>.Task
		{
			get
			{
				return task;
			}
			set
			{
				task = value;
			}
		}

		internal TaskNotifier()
		{
		}

		public static implicit operator Task<T>?(TaskNotifier<T>? notifier)
		{
			return notifier?.task;
		}
	}

	[ObservableProperty]
	private string _accountLevel;

	[ObservableProperty]
	private Visibility _active = Visibility.Collapsed;

	[ObservableProperty]
	private IdentityData _identityData;

	[ObservableProperty]
	private IgnData _ignData;

	[ObservableProperty]
	private MatchHistoryData _matchHistoryData;

	[ObservableProperty]
	private PlayerUIData _playerUiData;

	[ObservableProperty]
	private RankData _rankData;

	[ObservableProperty]
	private SkinData _skinData;

	[ObservableProperty]
	private string _teamId;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string AccountLevel
	{
		get
		{
			return _accountLevel;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_accountLevel, value))
			{
				_accountLevel = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.AccountLevelPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Visibility Active
	{
		get
		{
			return _active;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_active, value))
			{
				_active = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.ActivePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public IdentityData IdentityData
	{
		get
		{
			return _identityData;
		}
		set
		{
			if (!EqualityComparer<IdentityData>.Default.Equals(_identityData, value))
			{
				_identityData = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.IdentityDataPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public IgnData IgnData
	{
		get
		{
			return _ignData;
		}
		set
		{
			if (!EqualityComparer<IgnData>.Default.Equals(_ignData, value))
			{
				_ignData = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.IgnDataPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public MatchHistoryData MatchHistoryData
	{
		get
		{
			return _matchHistoryData;
		}
		set
		{
			if (!EqualityComparer<MatchHistoryData>.Default.Equals(_matchHistoryData, value))
			{
				_matchHistoryData = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.MatchHistoryDataPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public PlayerUIData PlayerUiData
	{
		get
		{
			return _playerUiData;
		}
		set
		{
			if (!EqualityComparer<PlayerUIData>.Default.Equals(_playerUiData, value))
			{
				_playerUiData = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.PlayerUiDataPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public RankData RankData
	{
		get
		{
			return _rankData;
		}
		set
		{
			if (!EqualityComparer<RankData>.Default.Equals(_rankData, value))
			{
				_rankData = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.RankDataPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public SkinData SkinData
	{
		get
		{
			return _skinData;
		}
		set
		{
			if (!EqualityComparer<SkinData>.Default.Equals(_skinData, value))
			{
				_skinData = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.SkinDataPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string TeamId
	{
		get
		{
			return _teamId;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_teamId, value))
			{
				_teamId = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.TeamIdPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[ExcludeFromCodeCoverage]
	public event PropertyChangedEventHandler? PropertyChanged;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
	{
		this.PropertyChanged?.Invoke(this, e);
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetProperty<T>([NotNullIfNotNull("newValue")] ref T field, T newValue, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, newValue))
		{
			return false;
		}
		field = newValue;
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetProperty<T>([NotNullIfNotNull("newValue")] ref T field, T newValue, IEqualityComparer<T> comparer, [CallerMemberName] string? propertyName = null)
	{
		if (comparer.Equals(field, newValue))
		{
			return false;
		}
		field = newValue;
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetProperty<T>(T oldValue, T newValue, Action<T> callback, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(oldValue, newValue))
		{
			return false;
		}
		callback(newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetProperty<T>(T oldValue, T newValue, IEqualityComparer<T> comparer, Action<T> callback, [CallerMemberName] string? propertyName = null)
	{
		if (comparer.Equals(oldValue, newValue))
		{
			return false;
		}
		callback(newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetProperty<TModel, T>(T oldValue, T newValue, TModel model, Action<TModel, T> callback, [CallerMemberName] string? propertyName = null) where TModel : class
	{
		if (EqualityComparer<T>.Default.Equals(oldValue, newValue))
		{
			return false;
		}
		callback(model, newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetProperty<TModel, T>(T oldValue, T newValue, IEqualityComparer<T> comparer, TModel model, Action<TModel, T> callback, [CallerMemberName] string? propertyName = null) where TModel : class
	{
		if (comparer.Equals(oldValue, newValue))
		{
			return false;
		}
		callback(model, newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetPropertyAndNotifyOnCompletion([NotNull] ref TaskNotifier? taskNotifier, Task? newValue, [CallerMemberName] string? propertyName = null)
	{
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier()), newValue, delegate
		{
		}, propertyName);
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetPropertyAndNotifyOnCompletion([NotNull] ref TaskNotifier? taskNotifier, Task? newValue, Action<Task?> callback, [CallerMemberName] string? propertyName = null)
	{
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier()), newValue, callback, propertyName);
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetPropertyAndNotifyOnCompletion<T>([NotNull] ref TaskNotifier<T>? taskNotifier, Task<T>? newValue, [CallerMemberName] string? propertyName = null)
	{
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier<T>()), newValue, delegate
		{
		}, propertyName);
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetPropertyAndNotifyOnCompletion<T>([NotNull] ref TaskNotifier<T>? taskNotifier, Task<T>? newValue, Action<Task<T>?> callback, [CallerMemberName] string? propertyName = null)
	{
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier<T>()), newValue, callback, propertyName);
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private bool SetPropertyAndNotifyOnCompletion<TTask>(ITaskNotifier<TTask> taskNotifier, TTask? newValue, Action<TTask?> callback, [CallerMemberName] string? propertyName = null) where TTask : Task
	{
		TTask newValue2 = newValue;
		string propertyName2 = propertyName;
		if (taskNotifier.Task == newValue2)
		{
			return false;
		}
		bool num = newValue2?.IsCompleted ?? true;
		taskNotifier.Task = newValue2;
		OnPropertyChanged(propertyName2);
		if (num)
		{
			callback(newValue2);
			return true;
		}
		MonitorTask();
		return true;
		async void MonitorTask()
		{
			try
			{
				await newValue2;
			}
			catch
			{
			}
			if (taskNotifier.Task == newValue2)
			{
				OnPropertyChanged(propertyName2);
			}
			callback(newValue2);
		}
	}
}
