using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Toolkit.Mvvm.ComponentModel;
using Microsoft.Toolkit.Mvvm.ComponentModel.__Internals;
using Microsoft.Toolkit.Mvvm.DependencyInjection;
using Microsoft.Toolkit.Mvvm.Input;

namespace WAIUA.ViewModels;

public class MainViewModel : ObservableObject
{
	[ObservableProperty]
	private ObservableObject? _selectedViewModel;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	private RelayCommand? navigateHomeCommand;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	private RelayCommand? navigateInfoCommand;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	private RelayCommand? navigateSettingsCommand;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	private RelayCommand? navigateMatchCommand;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public IRelayCommand NavigateHomeCommand => navigateHomeCommand ?? (navigateHomeCommand = new RelayCommand(NavigateHome));

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public IRelayCommand NavigateInfoCommand => navigateInfoCommand ?? (navigateInfoCommand = new RelayCommand(NavigateInfo));

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public IRelayCommand NavigateSettingsCommand => navigateSettingsCommand ?? (navigateSettingsCommand = new RelayCommand(NavigateSettings));

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ICommandGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public IRelayCommand NavigateMatchCommand => navigateMatchCommand ?? (navigateMatchCommand = new RelayCommand(NavigateMatch));

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public ObservableObject? SelectedViewModel
	{
		get
		{
			return _selectedViewModel;
		}
		set
		{
			if (!EqualityComparer<ObservableObject>.Default.Equals(_selectedViewModel, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangedOrChangingArgs.SelectedViewModelPropertyChangingEventArgs);
				_selectedViewModel = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.SelectedViewModelPropertyChangedEventArgs);
			}
		}
	}

	public MainViewModel()
	{
		SelectedViewModel = Ioc.Default.GetRequiredService<HomeViewModel>();
	}

	[ICommand]
	public void NavigateHome()
	{
		SelectedViewModel = Ioc.Default.GetRequiredService<HomeViewModel>();
	}

	[ICommand]
	public void NavigateInfo()
	{
		SelectedViewModel = Ioc.Default.GetRequiredService<InfoViewModel>();
	}

	[ICommand]
	public void NavigateSettings()
	{
		SelectedViewModel = Ioc.Default.GetRequiredService<SettingsViewModel>();
	}

	[ICommand]
	public void NavigateMatch()
	{
		SelectedViewModel = Ioc.Default.GetRequiredService<MatchViewModel>();
	}
}
