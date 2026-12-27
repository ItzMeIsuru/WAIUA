using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Xml;
using AutoUpdaterDotNET;
using WAIUA.Helpers;
using WAIUA.Properties;

namespace WAIUA.Views;

public partial class Settings : System.Windows.Controls.UserControl
{
	private readonly List<CultureInfo> _languageList = new List<CultureInfo>();

	public Settings()
	{
		InitializeComponent();
	}

	private async Task CheckAuthAsync()
	{
		AuthStatusBox.Text = WAIUA.Properties.Resources.Refreshing;
		if (!(await Checks.CheckLoginAsync().ConfigureAwait(continueOnCapturedContext: false)))
		{
			AuthStatusBox.Text = WAIUA.Properties.Resources.AuthStatusFail;
			return;
		}
		TextBlock authStatusBox = AuthStatusBox;
		string authStatusAuthAs = WAIUA.Properties.Resources.AuthStatusAuthAs;
		authStatusBox.Text = authStatusAuthAs + " " + await Login.GetNameServiceGetUsernameAsync(Constants.Ppuuid).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async void Button_Click1Async(object sender, RoutedEventArgs e)
	{
		string ver = Assembly.GetExecutingAssembly().GetName().Version.ToString();
		CurrentVersion.Text = ver;
		LatestVersion.Text = ver;
		await ValApi.UpdateFilesAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	private static Task<string> GetLatestVersionAsync()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load("https://raw.githubusercontent.com/Soneliem/WAIUA/master/WAIUA/VersionInfo.xml");
		return Task.FromResult(xmlDocument.GetElementsByTagName("version")[0].InnerText);
	}

	private async void Button_Click2Async(object sender, RoutedEventArgs e)
	{
		Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
		await CheckAuthAsync().ConfigureAwait(continueOnCapturedContext: false);
		Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
	}

	private async void Button_Click3Async(object sender, RoutedEventArgs e)
	{
		Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
		if (await Checks.CheckLocalAsync().ConfigureAwait(continueOnCapturedContext: false))
		{
			await Login.LocalLoginAsync().ConfigureAwait(continueOnCapturedContext: false);
			await Login.LocalRegionAsync().ConfigureAwait(continueOnCapturedContext: false);
			await CheckAuthAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			AuthStatusBox.Text = WAIUA.Properties.Resources.NoValGame;
		}
		Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
	}

	private async void Button_Click4Async(object sender, RoutedEventArgs e)
	{
		await ValApi.CheckAndUpdateJsonAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	private async void Button_Click5Async(object sender, RoutedEventArgs e)
	{
		await ValApi.UpdateFilesAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	private void ListBox_SelectedAsync(object sender, SelectionChangedEventArgs e)
	{
		int selectedIndex = ((System.Windows.Controls.ComboBox)sender).SelectedIndex;
		Thread.CurrentThread.CurrentCulture = _languageList[selectedIndex];
		Thread.CurrentThread.CurrentUICulture = _languageList[selectedIndex];
		WAIUA.Properties.Settings.Default.Language = _languageList[selectedIndex].TwoLetterISOLanguageName;
		ValApi.UpdateFilesAsync().ConfigureAwait(continueOnCapturedContext: false);
		System.Windows.Application.Current.Shutdown();
		System.Windows.Forms.Application.Restart();
	}

	private static Task<IEnumerable<CultureInfo>> GetAvailableCulturesAsync()
	{
		List<CultureInfo> list = new List<CultureInfo>();
		ResourceManager resourceManager = new ResourceManager(typeof(Resources));
		CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.AllCultures);
		foreach (CultureInfo cultureInfo in cultures)
		{
			try
			{
				if (!cultureInfo.Equals(CultureInfo.InvariantCulture) && resourceManager.GetResourceSet(cultureInfo, createIfNotExists: true, tryParents: false) != null)
				{
					list.Add(cultureInfo);
				}
			}
			catch (CultureNotFoundException)
			{
			}
		}
		resourceManager.ReleaseAllResources();
		return Task.FromResult((IEnumerable<CultureInfo>)list);
	}

	private async void LanguageList_OnDropDownOpenedAsync(object sender, EventArgs e)
	{
		Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
		if (LanguageCombo.Items.Count == 0)
		{
			foreach (CultureInfo item in await GetAvailableCulturesAsync().ConfigureAwait(continueOnCapturedContext: false))
			{
				LanguageCombo.Items.Add(item.NativeName);
				_languageList.Add(item);
			}
		}
		Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
	}

}
