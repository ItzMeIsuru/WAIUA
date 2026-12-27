using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Resources;
using RestSharp;
using WAIUA.Objects;
using WAIUA.Properties;

namespace WAIUA.Helpers;

public static class ValApi
{
	private static readonly RestClient Client;

	private static readonly RestClient MediaClient;

	private static readonly SemaphoreSlim UpdateGate = new SemaphoreSlim(1, 1);

	private static Task _startupUpdateTask = Task.CompletedTask;

	private static Urls _mapsInfo;

	private static Urls _agentsInfo;

	private static Urls _ranksInfo;

	private static Urls _versionInfo;

	private static Urls _skinsInfo;

	private static Urls _weaponSkinsInfo;

	private static Urls _cardsInfo;

	private static Urls _spraysInfo;

	private static Urls _flexInfo;

	private static Urls _gamemodeInfo;

	private static List<Urls> _allInfo;

	private static readonly Dictionary<string, string> ValApiLanguages;

	static ValApi()
	{
		ValApiLanguages = new Dictionary<string, string>
		{
			{ "ar", "ar-AE" },
			{ "de", "de-DE" },
			{ "en", "en-US" },
			{ "es", "es-ES" },
			{ "fr", "fr-FR" },
			{ "id", "id-ID" },
			{ "it", "it-IT" },
			{ "ja", "ja-JP" },
			{ "ko", "ko-KR" },
			{ "pl", "pl-PL" },
			{ "pt", "pt-BR" },
			{ "ru", "ru-RU" },
			{ "th", "th-TH" },
			{ "tr", "tr-TR" },
			{ "vi", "vi-VN" },
			{ "zh", "zh-CN" }
		};
		Client = new RestClient("https://valorant-api.com/v1");
		MediaClient = new RestClient();
	}

	public static void StartBackgroundUpdate()
	{
		_startupUpdateTask = CheckAndUpdateJsonAsync();
	}

	public static async Task EnsureUpdatedAsync()
	{
		try
		{
			await _startupUpdateTask.ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
		}
	}

	private static async Task WriteFileAtomicAsync(string path, string content)
	{
		string tmp = path + ".tmp";
		await File.WriteAllTextAsync(tmp, content).ConfigureAwait(continueOnCapturedContext: false);
		File.Move(tmp, path, overwrite: true);
	}

	private static async Task<string> GetValApiVersionAsync()
	{
		RestRequest request = new RestRequest("/version");
		RestResponse<VapiVersionResponse> restResponse = await Client.ExecuteGetAsync<VapiVersionResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		return (!restResponse.IsSuccessful || restResponse.Data?.Data == null) ? null : restResponse.Data.Data.BuildDate;
	}

	private static async Task<string> GetLocalValApiVersionAsync()
	{
		string path = Constants.LocalAppDataPath + "\\ValAPI\\version.txt";
		if (!File.Exists(path))
		{
			return null;
		}
		try
		{
			string[] lines = await File.ReadAllLinesAsync(path).ConfigureAwait(continueOnCapturedContext: false);
			return lines.Length > 1 ? lines[1] : "";
		}
		catch
		{
			return "";
		}
	}

	private static Task GetUrlsAsync()
	{
		string valueOrDefault = ValApiLanguages.GetValueOrDefault(WAIUA.Properties.Settings.Default.Language, "en-US");
		_mapsInfo = new Urls
		{
			Name = "Maps",
			Filepath = Constants.LocalAppDataPath + "\\ValAPI\\maps.txt",
			Url = "/maps?language=" + valueOrDefault
		};
		_agentsInfo = new Urls
		{
			Name = "Agents",
			Filepath = Constants.LocalAppDataPath + "\\ValAPI\\agents.txt",
			Url = "/agents?language=" + valueOrDefault
		};
		_skinsInfo = new Urls
		{
			Name = "Skins",
			Filepath = Constants.LocalAppDataPath + "\\ValAPI\\skinchromas.txt",
			Url = "/weapons/skinchromas?language=" + valueOrDefault
		};
		_weaponSkinsInfo = new Urls
		{
			Name = "WeaponSkins",
			Filepath = Constants.LocalAppDataPath + "\\ValAPI\\weaponskins.txt",
			Url = "/weapons/skins?language=" + valueOrDefault
		};
		_cardsInfo = new Urls
		{
			Name = "Cards",
			Filepath = Constants.LocalAppDataPath + "\\ValAPI\\cards.txt",
			Url = "/playercards?language=" + valueOrDefault
		};
		_spraysInfo = new Urls
		{
			Name = "Sprays",
			Filepath = Constants.LocalAppDataPath + "\\ValAPI\\sprays.txt",
			Url = "/sprays?language=" + valueOrDefault
		};
		_flexInfo = new Urls
		{
			Name = "Flex",
			Filepath = Constants.LocalAppDataPath + "\\ValAPI\\flex.txt",
			Url = "/flex?language=" + valueOrDefault
		};
		_ranksInfo = new Urls
		{
			Name = "Ranks",
			Filepath = Constants.LocalAppDataPath + "\\ValAPI\\competitivetiers.txt",
			Url = "/competitivetiers?language=" + valueOrDefault
		};
		_versionInfo = new Urls
		{
			Name = "Version",
			Filepath = Constants.LocalAppDataPath + "\\ValAPI\\version.txt",
			Url = "/version"
		};
		_gamemodeInfo = new Urls
		{
			Name = "Gamemode",
			Filepath = Constants.LocalAppDataPath + "\\ValAPI\\gamemode.txt",
			Url = "/gamemodes?language=" + valueOrDefault
		};
		_allInfo = new List<Urls> { _mapsInfo, _agentsInfo, _ranksInfo, _versionInfo, _skinsInfo, _weaponSkinsInfo, _cardsInfo, _spraysInfo, _flexInfo, _gamemodeInfo };
		return Task.CompletedTask;
	}

	private static async Task UpdateSkinsDictionary()
	{
		RestRequest request = new RestRequest(_skinsInfo.Url);
		RestResponse<ValApiSkinsResponse> restResponse = await Client.ExecuteGetAsync<ValApiSkinsResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		if (restResponse.IsSuccessful)
		{
			Dictionary<Guid, ValNameImage> dictionary = new Dictionary<Guid, ValNameImage>();
			if (restResponse.Data?.Data != null)
			{
				foreach (ValApiSkins valApiSkins in restResponse.Data.Data)
				{
					dictionary.TryAdd(valApiSkins.Uuid, new ValNameImage
					{
						Name = valApiSkins.DisplayName,
						Image = valApiSkins.FullRender ?? valApiSkins.DisplayIcon
					});
				}
			}
			await WriteFileAtomicAsync(_skinsInfo.Filepath, JsonSerializer.Serialize(dictionary)).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			Constants.Log.Error("UpdateSkinsDictionary Failed, Response:{error}", restResponse.ErrorException);
		}
	}

	private static async Task UpdateWeaponSkinsDictionary()
	{
		RestRequest request = new RestRequest(_weaponSkinsInfo.Url);
		RestResponse<ValApiWeaponSkinsResponse> restResponse = await Client.ExecuteGetAsync<ValApiWeaponSkinsResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		if (restResponse.IsSuccessful)
		{
			Dictionary<Guid, ValNameImage> dictionary = new Dictionary<Guid, ValNameImage>();
			if (restResponse.Data?.Data != null)
			{
				foreach (ValApiWeaponSkin skin in restResponse.Data.Data)
				{
					Uri img = skin.DisplayIcon ?? skin.Chromas?.FirstOrDefault()?.FullRender ?? skin.Chromas?.FirstOrDefault()?.DisplayIcon;
					dictionary.TryAdd(skin.Uuid, new ValNameImage
					{
						Name = skin.DisplayName,
						Image = img
					});
				}
			}
			await WriteFileAtomicAsync(_weaponSkinsInfo.Filepath, JsonSerializer.Serialize(dictionary)).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			Constants.Log.Error("UpdateWeaponSkinsDictionary Failed, Response:{error}", restResponse.ErrorException);
		}
	}

	private static async Task UpdateCardsDictionary()
	{
		RestRequest request = new RestRequest(_cardsInfo.Url);
		RestResponse<ValApiCardsResponse> restResponse = await Client.ExecuteGetAsync<ValApiCardsResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		if (restResponse.IsSuccessful)
		{
			Dictionary<Guid, ValCard> dictionary = new Dictionary<Guid, ValCard>();
			if (restResponse.Data?.Data != null)
			{
				foreach (ValApiCards valApiCards in restResponse.Data.Data)
				{
					dictionary.TryAdd(valApiCards.Uuid, new ValCard
					{
						Name = valApiCards.DisplayName,
						Image = valApiCards.DisplayIcon,
						FullImage = valApiCards.LargeArt
					});
				}
			}
			await WriteFileAtomicAsync(_cardsInfo.Filepath, JsonSerializer.Serialize(dictionary)).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			Constants.Log.Error("UpdateCardsDictionary Failed, Response:{error}", restResponse.ErrorException);
		}
	}

	private static async Task UpdateSpraysDictionary()
	{
		RestRequest request = new RestRequest(_spraysInfo.Url);
		RestResponse<ValApiSpraysResponse> restResponse = await Client.ExecuteGetAsync<ValApiSpraysResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		if (restResponse.IsSuccessful)
		{
			Dictionary<Guid, ValNameImage> dictionary = new Dictionary<Guid, ValNameImage>();
			if (restResponse.Data?.Data != null)
			{
				foreach (Datum datum in restResponse.Data.Data)
				{
					dictionary.TryAdd(datum.Uuid, new ValNameImage
					{
						Name = datum.DisplayName,
						Image = datum.FullTransparentIcon ?? datum.FullIcon ?? datum.DisplayIcon
					});
				}
			}
			await WriteFileAtomicAsync(_spraysInfo.Filepath, JsonSerializer.Serialize(dictionary)).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			Constants.Log.Error("UpdateSpraysDictionary Failed, Response:{error}", restResponse.ErrorException);
		}
	}

	private static async Task UpdateFlexDictionary()
	{
		RestRequest request = new RestRequest(_flexInfo.Url);
		RestResponse<ValApiFlexResponse> restResponse = await Client.ExecuteGetAsync<ValApiFlexResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		if (restResponse.IsSuccessful)
		{
			Dictionary<Guid, ValNameImage> dictionary = new Dictionary<Guid, ValNameImage>();
			if (restResponse.Data?.Data != null)
			{
				foreach (ValApiFlex flex in restResponse.Data.Data)
				{
					dictionary.TryAdd(flex.Uuid, new ValNameImage
					{
						Name = flex.DisplayName,
						Image = flex.DisplayIcon
					});
				}
			}
			await WriteFileAtomicAsync(_flexInfo.Filepath, JsonSerializer.Serialize(dictionary)).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			Constants.Log.Error("UpdateFlexDictionary Failed, Response:{error}", restResponse.ErrorException);
		}
	}

	public static async Task UpdateCosmeticsAsync()
	{
		await UpdateGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			await GetUrlsAsync().ConfigureAwait(continueOnCapturedContext: false);
			string dir = Constants.LocalAppDataPath + "\\ValAPI";
			if (!Directory.Exists(dir))
			{
				Directory.CreateDirectory(dir);
			}
			await Task.WhenAll(
				UpdateSkinsDictionary(),
				UpdateWeaponSkinsDictionary(),
				UpdateCardsDictionary(),
				UpdateSpraysDictionary(),
				UpdateFlexDictionary()
			).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			Constants.Log.Error("UpdateCosmeticsAsync Failed, Response:{error}", ex);
		}
		finally
		{
			UpdateGate.Release();
		}
	}

	public static async Task UpdateFilesAsync()
	{
		await UpdateGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			await GetUrlsAsync().ConfigureAwait(continueOnCapturedContext: false);
			if (!Directory.Exists(Constants.LocalAppDataPath + "\\ValAPI"))
			{
				Directory.CreateDirectory(Constants.LocalAppDataPath + "\\ValAPI");
			}
			try
			{
				await Task.WhenAll(
					UpdateVersion(),
					UpdateRanksDictionary(),
					UpdateAgentsDictionary(),
					UpdateMapsDictionary(),
					UpdateSkinsDictionary(),
					UpdateWeaponSkinsDictionary(),
					UpdateCardsDictionary(),
					UpdateSpraysDictionary(),
					UpdateFlexDictionary(),
					UpdateGamemodeDictionary()
				).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception propertyValue)
			{
				Constants.Log.Error("UpdateFilesAsync Parallel Tasks Failed, Response:{error}", propertyValue);
			}
		}
		catch (Exception propertyValue2)
		{
			Constants.Log.Error("UpdateFilesAsync Failed, Response:{error}", propertyValue2);
		}
		finally
		{
			UpdateGate.Release();
		}
		static async Task UpdateAgentsDictionary()
		{
			RestRequest request8 = new RestRequest(_agentsInfo.Url);
			RestResponse<ValApiAgentsResponse> restResponse6 = await Client.ExecuteGetAsync<ValApiAgentsResponse>(request8).ConfigureAwait(continueOnCapturedContext: false);
			if (restResponse6.IsSuccessful)
			{
				Dictionary<Guid, string> agentsDictionary = new Dictionary<Guid, string>();
				if (!Directory.Exists(Constants.LocalAppDataPath + "\\ValAPI\\agentsimg"))
				{
					Directory.CreateDirectory(Constants.LocalAppDataPath + "\\ValAPI\\agentsimg");
				}
				if (restResponse6.Data != null)
				{
					ValApiAgents[] data6 = restResponse6.Data.Data;
					foreach (ValApiAgents valApiAgents in data6)
					{
						agentsDictionary.TryAdd(valApiAgents.Uuid, valApiAgents.DisplayName);
						string fileName3 = Constants.LocalAppDataPath + $"\\ValAPI\\agentsimg\\{valApiAgents.Uuid}.png";
						RestRequest request9 = new RestRequest(valApiAgents.DisplayIcon);
						byte[] array3 = await MediaClient.DownloadDataAsync(request9).ConfigureAwait(continueOnCapturedContext: false);
						if (array3 != null)
						{
							await File.WriteAllBytesAsync(fileName3, array3).ConfigureAwait(continueOnCapturedContext: false);
						}
					}
				}
				await WriteFileAtomicAsync(_agentsInfo.Filepath, JsonSerializer.Serialize(agentsDictionary)).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				Constants.Log.Error("updateAgentsDictionary Failed, Response:{error}", restResponse6.ErrorException);
			}
		}
		static async Task UpdateGamemodeDictionary()
		{
			RestRequest request = new RestRequest(_gamemodeInfo.Url);
			RestResponse<ValApiGamemodeResponse> restResponse = await Client.ExecuteGetAsync<ValApiGamemodeResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
			if (restResponse.IsSuccessful)
			{
				Dictionary<Guid, string> gamemodeDictionary = new Dictionary<Guid, string>();
				if (!Directory.Exists(Constants.LocalAppDataPath + "\\ValAPI\\gamemodeimg"))
				{
					Directory.CreateDirectory(Constants.LocalAppDataPath + "\\ValAPI\\gamemodeimg");
				}
				if (restResponse.Data != null)
				{
					ValApiGamemode[] data = restResponse.Data.Data;
					foreach (ValApiGamemode valApiGamemode in data)
					{
						if (!(valApiGamemode.DisplayIcon == null))
						{
							gamemodeDictionary.TryAdd(valApiGamemode.Uuid, valApiGamemode.DisplayName);
							string fileName = Constants.LocalAppDataPath + $"\\ValAPI\\gamemodeimg\\{valApiGamemode.Uuid}.png";
							RestRequest request2 = new RestRequest(valApiGamemode.DisplayIcon);
							byte[] array = await MediaClient.DownloadDataAsync(request2).ConfigureAwait(continueOnCapturedContext: false);
							if (array != null)
							{
								await File.WriteAllBytesAsync(fileName, array).ConfigureAwait(continueOnCapturedContext: false);
							}
						}
					}
				}
				await WriteFileAtomicAsync(_gamemodeInfo.Filepath, JsonSerializer.Serialize(gamemodeDictionary)).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				Constants.Log.Error("updateGamemodeDictionary Failed, Response:{error}", restResponse.ErrorException);
			}
		}
		static async Task UpdateMapsDictionary()
		{
			RestRequest request6 = new RestRequest(_mapsInfo.Url);
			RestResponse<ValApiMapsResponse> restResponse5 = await Client.ExecuteGetAsync<ValApiMapsResponse>(request6).ConfigureAwait(continueOnCapturedContext: false);
			if (restResponse5.IsSuccessful)
			{
				Dictionary<string, ValMap> mapsDictionary = new Dictionary<string, ValMap>();
				if (!Directory.Exists(Constants.LocalAppDataPath + "\\ValAPI\\mapsimg"))
				{
					Directory.CreateDirectory(Constants.LocalAppDataPath + "\\ValAPI\\mapsimg");
				}
				if (restResponse5.Data?.Data != null)
				{
					VapiMaps[] data5 = restResponse5.Data.Data;
					foreach (VapiMaps vapiMaps in data5)
					{
						mapsDictionary.TryAdd(vapiMaps.MapUrl, new ValMap
						{
							Name = vapiMaps.DisplayName,
							UUID = vapiMaps.Uuid
						});
						string fileName2 = Constants.LocalAppDataPath + $"\\ValAPI\\mapsimg\\{vapiMaps.Uuid}.png";
						RestRequest request7 = new RestRequest(vapiMaps.ListViewIcon);
						byte[] array2 = await MediaClient.DownloadDataAsync(request7).ConfigureAwait(continueOnCapturedContext: false);
						if (array2 != null)
						{
							await File.WriteAllBytesAsync(fileName2, array2).ConfigureAwait(continueOnCapturedContext: false);
						}
					}
				}
				await WriteFileAtomicAsync(_mapsInfo.Filepath, JsonSerializer.Serialize(mapsDictionary)).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				Constants.Log.Error("updateMapsDictionary Failed, Response:{error}", restResponse5.ErrorException);
			}
		}
		static async Task UpdateRanksDictionary()
		{
			RestRequest request10 = new RestRequest(_ranksInfo.Url);
			RestResponse<ValApiRanksResponse> restResponse7 = await Client.ExecuteGetAsync<ValApiRanksResponse>(request10).ConfigureAwait(continueOnCapturedContext: false);
			if (restResponse7.IsSuccessful)
			{
				Dictionary<int, string> ranksDictionary = new Dictionary<int, string>();
				if (!Directory.Exists(Constants.LocalAppDataPath + "\\ValAPI\\ranksimg"))
				{
					Directory.CreateDirectory(Constants.LocalAppDataPath + "\\ValAPI\\ranksimg");
				}
				if (restResponse7.Data != null)
				{
					Tier[] tiers = restResponse7.Data.Data.Last().Tiers;
					foreach (Tier tier in tiers)
					{
						int tierTier = tier.TierTier;
						ranksDictionary.TryAdd(tierTier, tier.TierName);
						switch (tierTier)
						{
						case 0:
						{
							StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri("pack://application:,,,/Assets/0.png"));
							using (MemoryStream ms = new MemoryStream())
							{
								if (resourceStream != null)
								{
									await resourceStream.Stream.CopyToAsync(ms);
									byte[] bytes = ms.ToArray();
									await File.WriteAllBytesAsync(Constants.LocalAppDataPath + "\\ValAPI\\ranksimg\\0.png", bytes);
								}
							}
							break;
						}
						default:
						{
							string fileName4 = Constants.LocalAppDataPath + $"\\ValAPI\\ranksimg\\{tierTier}.png";
							RestRequest request11 = new RestRequest(tier.LargeIcon);
							byte[] array4 = await MediaClient.DownloadDataAsync(request11).ConfigureAwait(continueOnCapturedContext: false);
							if (array4 != null)
							{
								await File.WriteAllBytesAsync(fileName4, array4).ConfigureAwait(continueOnCapturedContext: false);
							}
							break;
						}
						case 1:
						case 2:
							break;
						}
					}
				}
				await WriteFileAtomicAsync(_ranksInfo.Filepath, JsonSerializer.Serialize(ranksDictionary)).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				Constants.Log.Error("updateRanksDictionary Failed, Response:{error}", restResponse7.ErrorException);
			}
		}
		static async Task UpdateVersion()
		{
			RestRequest request12 = new RestRequest(_versionInfo.Url);
			RestResponse<VapiVersionResponse> restResponse8 = await Client.ExecuteGetAsync<VapiVersionResponse>(request12).ConfigureAwait(continueOnCapturedContext: false);
			if (restResponse8.IsSuccessful && restResponse8.Data?.Data != null)
			{
				string[] contents = new string[2]
				{
					restResponse8.Data.Data.RiotClientVersion,
					restResponse8.Data.Data.BuildDate
				};
				await File.WriteAllLinesAsync(_versionInfo.Filepath, contents).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				Constants.Log.Error("updateVersion Failed, Response:{error}", restResponse8.ErrorException);
			}
		}
	}

	public static async Task CheckAndUpdateJsonAsync()
	{
		try
		{
			await GetUrlsAsync().ConfigureAwait(continueOnCapturedContext: false);
			string remoteVersion = await GetValApiVersionAsync().ConfigureAwait(continueOnCapturedContext: false);
			string localVersion = await GetLocalValApiVersionAsync().ConfigureAwait(continueOnCapturedContext: false);
			if ((remoteVersion != null && remoteVersion != localVersion) || _allInfo.Any((Urls url) => !File.Exists(url.Filepath)))
			{
				await UpdateFilesAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				// Always refresh skins, sprays, flex, and cards on startup so new bundles appear immediately even before version metadata changes.
				await UpdateCosmeticsAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception ex)
		{
			Constants.Log.Error("CheckAndUpdateJsonAsync Failed: {error}", ex);
		}
	}
}
