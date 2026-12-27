using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using RestSharp;

namespace WAIUA.Helpers;

public class Checks
{
	public static async Task<bool> CheckLoginAsync()
	{
		if (Constants.Region == null || Constants.Ppuuid == Guid.Empty)
		{
			return false;
		}
		RestClient client = new RestClient($"https://pd.{Constants.Region}.a.pvp.net/account-xp/v1/players/{Constants.Ppuuid}");
		RestRequest request = Login.AddRiotHeaders(new RestRequest());
		RestResponse restResponse = await client.ExecuteGetAsync(request).ConfigureAwait(continueOnCapturedContext: false);
		if (restResponse.IsSuccessful)
		{
			return true;
		}
		Constants.Log.Warning("CheckLoginAsync() failed. Response: {Response}", restResponse.ErrorException);
		return false;
	}

	public static async Task<bool> CheckLocalAsync()
	{
		string path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\Riot Games\\Riot Client\\Config\\lockfile";
		if (!File.Exists(path))
		{
			return false;
		}
		string lockFileString;
		await using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
		{
			using StreamReader streamReader = new StreamReader(fileStream, Encoding.UTF8);
			lockFileString = (string)streamReader.ReadToEnd().Clone();
			fileStream.Close();
			streamReader.Close();
		}
		string[] array = lockFileString.Split(":");
		Constants.Port = array[2];
		Constants.LPassword = array[3];
		return true;
	}

	public static async Task<bool> CheckMatchAsync()
	{
		RestClient client = new RestClient($"https://glz-{Constants.Shard}-1.{Constants.Region}.a.pvp.net/core-game/v1/players/{Constants.Ppuuid}");
		RestRequest request = Login.AddRiotHeaders(new RestRequest());
		if ((await client.ExecuteGetAsync(request).ConfigureAwait(continueOnCapturedContext: false)).IsSuccessful)
		{
			return true;
		}
		if ((await new RestClient($"https://glz-{Constants.Shard}-1.{Constants.Region}.a.pvp.net/pregame/v1/players/{Constants.Ppuuid}").ExecuteGetAsync(request).ConfigureAwait(continueOnCapturedContext: false)).IsSuccessful)
		{
			return true;
		}
		return false;
	}
}
