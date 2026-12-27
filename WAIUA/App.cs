using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using AutoUpdaterDotNET;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Toolkit.Mvvm.DependencyInjection;
using RestoreWindowPlace;
using Serilog;
using Serilog.Configuration;
using Serilog.Events;
using WAIUA.Helpers;
using WAIUA.Properties;
using WAIUA.ViewModels;

namespace WAIUA;

public partial class App : Application
{
	public WindowPlace WindowPlace { get; }

	public App()
	{
		base.Exit += Application_Exit;
		base.Dispatcher.UnhandledException += OnDispatcherUnhandledException;
		WindowPlace = new WindowPlace(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\WAIUA\\placement.config");
		if (string.IsNullOrEmpty(Settings.Default.Language))
		{
			Thread.CurrentThread.CurrentCulture = CultureInfo.InstalledUICulture;
			Thread.CurrentThread.CurrentUICulture = CultureInfo.InstalledUICulture;
			Settings.Default.Language = CultureInfo.InstalledUICulture.TwoLetterISOLanguageName;
		}
		else
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo(Settings.Default.Language);
			Thread.CurrentThread.CurrentUICulture = new CultureInfo(Settings.Default.Language);
		}
		Settings.Default.Save();
	}

	private static void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
	{
		Constants.Log.Error("Unhandled Exception: {Message}, {Stacktrace}", e.Exception.Message, e.Exception.StackTrace);
		e.Handled = true;
	}

	protected override void OnStartup(StartupEventArgs e)
	{
		base.OnStartup(e);
		Constants.LocalAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\WAIUA";
		Constants.Log = new LoggerConfiguration().MinimumLevel.Debug().WriteTo.Async(delegate(LoggerSinkConfiguration a)
		{
			a.File(Constants.LocalAppDataPath + "\\logs\\log.txt", LogEventLevel.Verbose, "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}", null, 1073741824L, null, buffered: false, shared: true, null, RollingInterval.Day, rollOnFileSizeLimit: false, 31);
		}).CreateLogger();
		Constants.Log.Information("Application Start. Version: {Version}", Assembly.GetExecutingAssembly().GetName().Version.ToString());
		ValApi.StartBackgroundUpdate();
		NamingConventionViewFactory implementationInstance = new NamingConventionViewFactory();
		Ioc.Default.ConfigureServices(new ServiceCollection().AddTransient<HomeViewModel>().AddTransient<InfoViewModel>().AddTransient<MatchViewModel>()
			.AddTransient<SettingsViewModel>()
			.AddSingleton<MainViewModel>()
			.AddSingleton((IViewFactory)implementationInstance)
			.BuildServiceProvider());
		base.MainWindow = new MainWindow();
		base.MainWindow.Show();
	}

	private void Application_Exit(object sender, ExitEventArgs e)
	{
		Constants.Log.Information("Application Stop");
		Settings.Default.Save();
		WindowPlace.Save();
	}
}
