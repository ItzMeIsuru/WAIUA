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
public class PlayerUIData : INotifyPropertyChanged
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
	private string _backgroundColour;

	[ObservableProperty]
	private string _partyColour;

	[ObservableProperty]
	private Guid _partyUuid;

	[ObservableProperty]
	private Guid _Puuid;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string BackgroundColour
	{
		get
		{
			return _backgroundColour;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_backgroundColour, value))
			{
				_backgroundColour = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.BackgroundColourPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string PartyColour
	{
		get
		{
			return _partyColour;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_partyColour, value))
			{
				_partyColour = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.PartyColourPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Guid PartyUuid
	{
		get
		{
			return _partyUuid;
		}
		set
		{
			if (!EqualityComparer<Guid>.Default.Equals(_partyUuid, value))
			{
				_partyUuid = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.PartyUuidPropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Guid Puuid
	{
		get
		{
			return _Puuid;
		}
		set
		{
			if (!EqualityComparer<Guid>.Default.Equals(_Puuid, value))
			{
				_Puuid = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.PuuidPropertyChangedEventArgs);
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
