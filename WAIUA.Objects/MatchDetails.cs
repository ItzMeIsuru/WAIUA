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
public class MatchDetails : INotifyPropertyChanged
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
	private string _gameMode;

	[ObservableProperty]
	private Uri _gameModeImage;

	[ObservableProperty]
	private string _map;

	[ObservableProperty]
	private Uri _mapImage;

	[ObservableProperty]
	private string _server;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string GameMode
	{
		get
		{
			return _gameMode;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gameMode, value))
			{
				_gameMode = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.GameModePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri GameModeImage
	{
		get
		{
			return _gameModeImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_gameModeImage, value))
			{
				_gameModeImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.GameModeImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string Map
	{
		get
		{
			return _map;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_map, value))
			{
				_map = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.MapPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri MapImage
	{
		get
		{
			return _mapImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_mapImage, value))
			{
				_mapImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.MapImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string Server
	{
		get
		{
			return _server;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_server, value))
			{
				_server = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.ServerPropertyChangedEventArgs);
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
