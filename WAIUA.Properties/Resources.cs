using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace WAIUA.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
public class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static ResourceManager ResourceManager
	{
		get
		{
			if (resourceMan == null)
			{
				resourceMan = new ResourceManager("WAIUA.Properties.Resources", typeof(Resources).Assembly);
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	public static string Account => ResourceManager.GetString("Account", resourceCulture);

	public static string Author => ResourceManager.GetString("Author", resourceCulture);

	public static string AuthStatusAuthAs => ResourceManager.GetString("AuthStatusAuthAs", resourceCulture);

	public static string AuthStatusButton => ResourceManager.GetString("AuthStatusButton", resourceCulture);

	public static string AuthStatusDefault => ResourceManager.GetString("AuthStatusDefault", resourceCulture);

	public static string AuthStatusFail => ResourceManager.GetString("AuthStatusFail", resourceCulture);

	public static string AuthStatusTitle => ResourceManager.GetString("AuthStatusTitle", resourceCulture);

	public static string AutoLoginExplanation => ResourceManager.GetString("AutoLoginExplanation", resourceCulture);

	public static string AutoLoginTitle => ResourceManager.GetString("AutoLoginTitle", resourceCulture);

	public static string CheckDownloadButton => ResourceManager.GetString("CheckDownloadButton", resourceCulture);

	public static string CheckDownloadTitle => ResourceManager.GetString("CheckDownloadTitle", resourceCulture);

	public static string CheckUpdates => ResourceManager.GetString("CheckUpdates", resourceCulture);

	public static string CurrentVersion => ResourceManager.GetString("CurrentVersion", resourceCulture);

	public static string Error => ResourceManager.GetString("Error", resourceCulture);

	public static string HighScore => ResourceManager.GetString("HighScore", resourceCulture);

	public static string Home => ResourceManager.GetString("Home", resourceCulture);

	public static string InfoTitle => ResourceManager.GetString("InfoTitle", resourceCulture);

	public static string JoinDiscord => ResourceManager.GetString("JoinDiscord", resourceCulture);

	public static string JoinDiscordSub => ResourceManager.GetString("JoinDiscordSub", resourceCulture);

	public static string Latestversion => ResourceManager.GetString("Latestversion", resourceCulture);

	public static string Login => ResourceManager.GetString("Login", resourceCulture);

	public static string Match => ResourceManager.GetString("Match", resourceCulture);

	public static string NoMatch => ResourceManager.GetString("NoMatch", resourceCulture);

	public static string NoValGame => ResourceManager.GetString("NoValGame", resourceCulture);

	public static string Player => ResourceManager.GetString("Player", resourceCulture);

	public static string QueueTime => ResourceManager.GetString("QueueTime", resourceCulture);

	public static string Refresh => ResourceManager.GetString("Refresh", resourceCulture);

	public static string Refreshing => ResourceManager.GetString("Refreshing", resourceCulture);

	public static string RefreshingIn => ResourceManager.GetString("RefreshingIn", resourceCulture);

	public static string RefreshMatch => ResourceManager.GetString("RefreshMatch", resourceCulture);

	public static string Score => ResourceManager.GetString("Score", resourceCulture);

	public static string SelLanguageTitle => ResourceManager.GetString("SelLanguageTitle", resourceCulture);

	public static string SettingsInfoExplanation1 => ResourceManager.GetString("SettingsInfoExplanation1", resourceCulture);

	public static string SettingsInfoExplanation2 => ResourceManager.GetString("SettingsInfoExplanation2", resourceCulture);

	public static string SettingsTitle => ResourceManager.GetString("SettingsTitle", resourceCulture);

	public static string SponsorsTitle => ResourceManager.GetString("SponsorsTitle", resourceCulture);

	public static string StartTrainer => ResourceManager.GetString("StartTrainer", resourceCulture);

	public static string Status => ResourceManager.GetString("Status", resourceCulture);

	public static string TrackerToolTip => ResourceManager.GetString("TrackerToolTip", resourceCulture);

	public static string Translator => ResourceManager.GetString("Translator", resourceCulture);

	public static string Valorant => ResourceManager.GetString("Valorant", resourceCulture);

	public static string YourParty => ResourceManager.GetString("YourParty", resourceCulture);

	internal Resources()
	{
	}
}
