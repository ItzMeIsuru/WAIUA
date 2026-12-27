using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.Toolkit.Mvvm.ComponentModel;
using Microsoft.Toolkit.Mvvm.ComponentModel.__Internals;

namespace WAIUA.Objects;

[INotifyPropertyChanged]
public class MatchHistoryData : INotifyPropertyChanged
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
	private int _previousGame;

	[ObservableProperty]
	private string _previousGameColour;

	[ObservableProperty]
	private int _previouspreviousGame;

	[ObservableProperty]
	private string _previouspreviousGameColour;

	[ObservableProperty]
	private int _previouspreviouspreviousGame;

	[ObservableProperty]
	private string _previouspreviouspreviousGameColour;

	[ObservableProperty]
	private int _rankProgress;

	private string _kdaText = "";
	private string _kdaDetailText = "";
	private string _kdaColour = "#9f97b0";
	private string _kdaTooltip = "";
	private System.Windows.Visibility _hasKda = System.Windows.Visibility.Collapsed;

	public string KdaText { get => _kdaText; set => SetProperty(ref _kdaText, value); }
	public string KdaDetailText { get => _kdaDetailText; set => SetProperty(ref _kdaDetailText, value); }
	public string KdaColour { get => _kdaColour; set => SetProperty(ref _kdaColour, value); }
	public string KdaTooltip { get => _kdaTooltip; set => SetProperty(ref _kdaTooltip, value); }
	public System.Windows.Visibility HasKda { get => _hasKda; set => SetProperty(ref _hasKda, value); }

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public int PreviousGame
	{
		get
		{
			return _previousGame;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_previousGame, value))
			{
				_previousGame = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.PreviousGamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string PreviousGameColour
	{
		get
		{
			return _previousGameColour;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_previousGameColour, value))
			{
				_previousGameColour = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.PreviousGameColourPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public int PreviouspreviousGame
	{
		get
		{
			return _previouspreviousGame;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_previouspreviousGame, value))
			{
				_previouspreviousGame = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.PreviouspreviousGamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string PreviouspreviousGameColour
	{
		get
		{
			return _previouspreviousGameColour;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_previouspreviousGameColour, value))
			{
				_previouspreviousGameColour = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.PreviouspreviousGameColourPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public int PreviouspreviouspreviousGame
	{
		get
		{
			return _previouspreviouspreviousGame;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_previouspreviouspreviousGame, value))
			{
				_previouspreviouspreviousGame = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.PreviouspreviouspreviousGamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string PreviouspreviouspreviousGameColour
	{
		get
		{
			return _previouspreviouspreviousGameColour;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_previouspreviouspreviousGameColour, value))
			{
				_previouspreviouspreviousGameColour = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.PreviouspreviouspreviousGameColourPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public int RankProgress
	{
		get
		{
			return _rankProgress;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_rankProgress, value))
			{
				_rankProgress = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.RankProgressPropertyChangedEventArgs);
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
