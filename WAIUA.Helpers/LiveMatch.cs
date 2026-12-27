using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using RestSharp;
using RestSharp.Serializers.Json;
using WAIUA.Objects;
using WAIUA.Properties;

namespace WAIUA.Helpers;

public class LiveMatch
{
	public delegate void UpdateProgress(int percentage);

	public MatchDetails MatchInfo { get; } = new MatchDetails();


	private static Guid Matchid { get; set; }

	private static Guid Partyid { get; set; }

	private static string Stage { get; set; }

	public string QueueId { get; set; }

	public string Status { get; set; }

	private static async Task<bool> CheckAndSetLiveMatchIdAsync()
	{
		RestClient client = new RestClient($"https://glz-{Constants.Shard}-1.{Constants.Region}.a.pvp.net/core-game/v1/players/{Constants.Ppuuid}");
		RestRequest request = Login.AddRiotHeaders(new RestRequest());
		RestResponse<MatchIDResponse> restResponse = await client.ExecuteGetAsync<MatchIDResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		if (restResponse.IsSuccessful)
		{
			Matchid = restResponse.Data.MatchId;
			Stage = "core";
			return true;
		}
		restResponse = await new RestClient($"https://glz-{Constants.Shard}-1.{Constants.Region}.a.pvp.net/pregame/v1/players/{Constants.Ppuuid}").ExecuteGetAsync<MatchIDResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		if (restResponse.IsSuccessful)
		{
			Matchid = restResponse.Data.MatchId;
			Stage = "pre";
			return true;
		}
		Constants.Log.Error("CheckAndSetLiveMatchIdAsync() failed. Response: {Response}", restResponse.ErrorException);
		return false;
	}

	public async Task<bool> CheckAndSetPartyIdAsync()
	{
		RestClient client = new RestClient($"https://glz-{Constants.Shard}-1.{Constants.Region}.a.pvp.net/parties/v1/players/{Constants.Ppuuid}");
		RestRequest request = Login.AddRiotHeaders(new RestRequest());
		RestResponse<PartyIdResponse> restResponse = await client.ExecuteGetAsync<PartyIdResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		if (!restResponse.IsSuccessful)
		{
			return false;
		}
		Partyid = restResponse.Data.CurrentPartyId;
		return true;
	}

	public static async Task<bool> LiveMatchChecksAsync()
	{
		if (await Checks.CheckLoginAsync().ConfigureAwait(continueOnCapturedContext: false))
		{
			await Login.LocalRegionAsync().ConfigureAwait(continueOnCapturedContext: false);
			return await CheckAndSetLiveMatchIdAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		if (!(await Checks.CheckLocalAsync().ConfigureAwait(continueOnCapturedContext: false)))
		{
			return false;
		}
		await Login.LocalLoginAsync().ConfigureAwait(continueOnCapturedContext: false);
		await Checks.CheckLoginAsync().ConfigureAwait(continueOnCapturedContext: false);
		await Login.LocalRegionAsync().ConfigureAwait(continueOnCapturedContext: false);
		return await CheckAndSetLiveMatchIdAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task<LiveMatchResponse> GetLiveMatchDetailsAsync()
	{
		RestClient client = new RestClient($"https://glz-{Constants.Shard}-1.{Constants.Region}.a.pvp.net/core-game/v1/matches/{Matchid}");
		RestRequest request = Login.AddRiotHeaders(new RestRequest());
		RestResponse<LiveMatchResponse> restResponse = await client.ExecuteGetAsync<LiveMatchResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		if (restResponse.IsSuccessful)
		{
			return restResponse.Data;
		}
		Constants.Log.Error("GetLiveMatchDetailsAsync() failed. Response: {Response}", restResponse.ErrorException);
		return null;
	}

	private static async Task<PreMatchResponse> GetPreMatchDetailsAsync()
	{
		RestClient client = new RestClient($"https://glz-{Constants.Shard}-1.{Constants.Region}.a.pvp.net/pregame/v1/matches/{Matchid}");
		RestRequest request = Login.AddRiotHeaders(new RestRequest());
		RestResponse<PreMatchResponse> restResponse = await client.ExecuteGetAsync<PreMatchResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		if (restResponse.IsSuccessful)
		{
			return restResponse.Data;
		}
		Constants.Log.Error("GetPreMatchDetailsAsync() failed. Response: {Response}", restResponse.ErrorException);
		return null;
	}

	private static async Task<PartyResponse> GetPartyDetailsAsync()
	{
		RestClient client = new RestClient($"https://glz-{Constants.Shard}-1.{Constants.Region}.a.pvp.net/parties/v1/parties/{Partyid}");
		RestRequest request = Login.AddRiotHeaders(new RestRequest());
		RestResponse<PartyResponse> restResponse = await client.ExecuteGetAsync<PartyResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		if (restResponse.IsSuccessful)
		{
			return restResponse.Data;
		}
		Constants.Log.Error("GetPreMatchDetailsAsync() failed. Response: {Response}", restResponse.ErrorException);
		return null;
	}

	public async Task<List<Player>> LiveMatchOutputAsync(UpdateProgress updateProgress)
	{
		List<Player> playerList = new List<Player>();
		List<Task<Player>> playerTasks = new List<Task<Player>>();
		SeasonData seasonData = new SeasonData();
		PresencesResponse presencesResponse = new PresencesResponse();
		if (Stage == "pre")
		{
			Status = "PREGAME";
			PreMatchResponse matchIdInfo = await GetPreMatchDetailsAsync().ConfigureAwait(continueOnCapturedContext: false);
			updateProgress(10);
			if (matchIdInfo != null)
			{
				PreMatchLoadoutsResponse preLoadouts = null;
				Task task = Task.Run(async () => seasonData = await GetSeasonsAsync().ConfigureAwait(continueOnCapturedContext: false));
				Task task2 = Task.Run(async () => presencesResponse = await GetPresencesAsync().ConfigureAwait(continueOnCapturedContext: false));
				Task taskPreLoadouts = Task.Run(async () => preLoadouts = await FetchPreMatchLoadoutsAsync().ConfigureAwait(continueOnCapturedContext: false));
				await Task.WhenAll(task, task2, taskPreLoadouts).ConfigureAwait(continueOnCapturedContext: false);
				sbyte index2 = 0;
				RiotPrePlayer[] players = matchIdInfo.AllyTeam.Players;
				foreach (RiotPrePlayer riotPlayer2 in players)
				{
					sbyte playerIndex = index2;
					RiotPrePlayer prePlayer = riotPlayer2;
					playerTasks.Add(GetPlayerInfo());
					index2 = (sbyte)(index2 + 1);
					async Task<Player> GetPlayerInfo()
					{
						Player player3 = new Player();
						try
						{
							Task<IdentityData> t5 = GetCardAsync(prePlayer.PlayerIdentity.PlayerCardId, playerIndex);
							Task<RankData> t6 = GetPlayerHistoryAsync(prePlayer.Subject, seasonData);
							Task<SkinData> tSkin = ResolvePreSkinInfoAsync(preLoadouts, playerIndex, prePlayer.PlayerIdentity.PlayerCardId, prePlayer.Subject);
							Task<PlayerUIData> t7 = GetPresenceInfoAsync(prePlayer.Subject, presencesResponse);
							await Task.WhenAll(t5, t6, tSkin, t7).ConfigureAwait(continueOnCapturedContext: false);
							player3.IdentityData = t5.Result;
							player3.RankData = t6.Result;
							player3.SkinData = tSkin.Result;
							player3.PlayerUiData = t7.Result;
							Player player4 = player3;
							player4.IgnData = await GetIgcUsernameAsync(prePlayer.Subject, prePlayer.PlayerIdentity.Incognito, player3.PlayerUiData.PartyUuid).ConfigureAwait(continueOnCapturedContext: false);
							player3.AccountLevel = ((!prePlayer.PlayerIdentity.HideAccountLevel) ? prePlayer.PlayerIdentity.AccountLevel.ToString() : "-");
							player3.TeamId = "Blue";
							player3.Active = Visibility.Visible;
						}
						catch (Exception propertyValue3)
						{
							Constants.Log.Error("GetPlayerInfo() (PRE) failed for player {index}: {e}", playerIndex, propertyValue3);
						}
						return player3;
					}
				}
				string gamePodId = matchIdInfo.GamePodId;
				if (Constants.GamePodsDictionary.TryGetValue(gamePodId, out var value))
				{
					MatchInfo.Server = "\ud83c\udf0d " + value;
				}
			}
		}
		else
		{
			Status = "INGAME";
			LiveMatchResponse matchIdInfo2 = await GetLiveMatchDetailsAsync().ConfigureAwait(continueOnCapturedContext: false);
			updateProgress(10);
			if (matchIdInfo2 != null)
			{
				MatchLoadoutsResponse matchLoadouts = null;
				Task task3 = Task.Run(async () => seasonData = await GetSeasonsAsync().ConfigureAwait(continueOnCapturedContext: false));
				Task task4 = Task.Run(async () => presencesResponse = await GetPresencesAsync().ConfigureAwait(continueOnCapturedContext: false));
				Task taskLoadouts = Task.Run(async () => matchLoadouts = await FetchMatchLoadoutsAsync().ConfigureAwait(continueOnCapturedContext: false));
				await Task.WhenAll(task3, task4, taskLoadouts).ConfigureAwait(continueOnCapturedContext: false);
				sbyte rawIndex = 0;
				RiotLivePlayer[] players2 = matchIdInfo2.Players;
				foreach (RiotLivePlayer riotPlayer in players2)
				{
					sbyte playerIndex = rawIndex;
					rawIndex = (sbyte)(rawIndex + 1);
					if (!riotPlayer.IsCoach)
					{
						RiotLivePlayer livePlayer = riotPlayer;
						playerTasks.Add(GetPlayerInfo());
						async Task<Player> GetPlayerInfo()
						{
							Player player = new Player();
							try
							{
								Task<IdentityData> t1 = GetAgentInfoAsync(livePlayer.CharacterId);
								Task<RankData> t2 = GetPlayerHistoryAsync(livePlayer.Subject, seasonData);
								Task<SkinData> t3 = ResolveMatchSkinInfoAsync(matchLoadouts, playerIndex, livePlayer.PlayerIdentity.PlayerCardId, livePlayer.Subject);
								Task<PlayerUIData> t4 = GetPresenceInfoAsync(livePlayer.Subject, presencesResponse);
								await Task.WhenAll(t1, t2, t3, t4).ConfigureAwait(continueOnCapturedContext: false);
								player.IdentityData = t1.Result;
								player.RankData = t2.Result;
								player.SkinData = t3.Result;
								player.PlayerUiData = t4.Result;
								Player player2 = player;
								player2.IgnData = await GetIgcUsernameAsync(livePlayer.Subject, livePlayer.PlayerIdentity.Incognito, player.PlayerUiData.PartyUuid).ConfigureAwait(continueOnCapturedContext: false);
								player.AccountLevel = ((!livePlayer.PlayerIdentity.HideAccountLevel) ? livePlayer.PlayerIdentity.AccountLevel.ToString() : "-");
								player.TeamId = livePlayer.TeamId;
								player.Active = Visibility.Visible;
							}
							catch (Exception propertyValue2)
							{
								Constants.Log.Error("GetPlayerInfo() (CORE) failed for player {index}: {e}", playerIndex, propertyValue2);
							}
							return player;
						}
					}
				}
				string gamePodId2 = matchIdInfo2.GamePodId;
				if (Constants.GamePodsDictionary.TryGetValue(gamePodId2, out var value2))
				{
					MatchInfo.Server = "\ud83c\udf0d " + value2;
				}
			}
		}
		List<Player> list = playerList;
		list.AddRange(await Task.WhenAll(playerTasks).ConfigureAwait(continueOnCapturedContext: false));
		updateProgress(75);
		List<string> list2 = new List<string> { "Red", "#32e2b2", "DarkOrange", "White", "DeepSkyBlue", "MediumPurple", "SaddleBrown" };
		List<string> list3 = new List<string>();
		list3.AddRange(Enumerable.Repeat("Transparent", playerList.Count));
		try
		{
			for (int j = 0; j < playerList.Count; j++)
			{
				if (playerList[j].PlayerUiData == null)
				{
					continue;
				}
				bool flag = false;
				Guid partyUuid = playerList[j].PlayerUiData.PartyUuid;
				for (int k = j; k < playerList.Count; k++)
				{
					if (!(list3[j] != "Transparent") && playerList[j] != playerList[k])
					{
						PlayerUIData playerUiData = playerList[k].PlayerUiData;
						if (playerUiData != null && !(playerUiData.PartyUuid != partyUuid) && !(partyUuid == Guid.Empty))
						{
							list3[k] = list2[0];
							flag = true;
						}
					}
				}
				if (flag)
				{
					list3[j] = list2[0];
					list2.RemoveAt(0);
				}
			}
			for (int l = 0; l < playerList.Count; l++)
			{
				playerList[l].PlayerUiData.PartyColour = list3[l];
			}
			updateProgress(100);
		}
		catch (Exception propertyValue)
		{
			Constants.Log.Error("LiveMatchOutputAsync() party colour  failed: {e}", propertyValue);
		}
		return playerList;
	}

	public async Task<List<Player>> PartyOutputAsync()
	{
		List<Player> playerList = new List<Player>();
		List<Task<Player>> playerTasks = new List<Task<Player>>();
		PartyResponse partyInfo = await GetPartyDetailsAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (partyInfo != null)
		{
			SeasonData seasonData = await GetSeasonsAsync().ConfigureAwait(continueOnCapturedContext: false);
			sbyte index = 0;
			Member[] members = partyInfo.Members;
			foreach (Member riotPlayer in members)
			{
				sbyte playerIndex = index;
				Member member = riotPlayer;
				playerTasks.Add(GetPlayerInfo());
				index = (sbyte)(index + 1);
				async Task<Player> GetPlayerInfo()
				{
					Player player = new Player();
					Task<IdentityData> t1 = GetCardAsync(member.PlayerIdentity.PlayerCardId, playerIndex);
					Task<MatchHistoryData> t2 = GetMatchHistoryAsync(member.Subject);
					Task<RankData> t3 = GetPlayerHistoryAsync(member.Subject, seasonData);
					Task<SkinData> t4 = GetPlayerLoadoutAsync(member.Subject, member.PlayerIdentity.PlayerCardId);
					await Task.WhenAll(t1, t2, t3, t4).ConfigureAwait(continueOnCapturedContext: false);
					player.IdentityData = t1.Result;
					player.MatchHistoryData = t2.Result;
					player.RankData = t3.Result;
					player.SkinData = t4.Result;
					player.PlayerUiData = new PlayerUIData
					{
						BackgroundColour = "#252A40",
						PartyUuid = Partyid,
						PartyColour = "Transparent",
						Puuid = member.PlayerIdentity.Subject
					};
					Player player2 = player;
					player2.IgnData = await GetIgcUsernameAsync(member.Subject, isIncognito: false, player.PlayerUiData.PartyUuid).ConfigureAwait(continueOnCapturedContext: false);
					player.AccountLevel = ((!member.PlayerIdentity.HideAccountLevel) ? member.PlayerIdentity.AccountLevel.ToString() : "-");
					player.TeamId = "Blue";
					player.Active = Visibility.Visible;
					return player;
				}
			}
		}
		List<Player> list = playerList;
		list.AddRange(await Task.WhenAll(playerTasks).ConfigureAwait(continueOnCapturedContext: false));
		return playerList;
	}

	private static async Task<IgnData> GetIgcUsernameAsync(Guid puuid, bool isIncognito, Guid partyId)
	{
		IgnData ignData = new IgnData();
		if (isIncognito && partyId != Constants.PPartyId)
		{
			ignData.Username = "----";
			ignData.TrackerEnabled = Visibility.Hidden;
			ignData.TrackerDisabled = Visibility.Visible;
		}
		else
		{
			IgnData ignData2 = ignData;
			ignData2.Username = await Login.GetNameServiceGetUsernameAsync(puuid).ConfigureAwait(continueOnCapturedContext: false);
			Uri uri = await TrackerAsync(ignData.Username).ConfigureAwait(continueOnCapturedContext: false);
			if (uri != null)
			{
				return new IgnData
				{
					TrackerEnabled = Visibility.Visible,
					TrackerDisabled = Visibility.Collapsed,
					TrackerUri = uri,
					Username = ignData.Username + " \ud83d\udd17"
				};
			}
			ignData.TrackerEnabled = Visibility.Hidden;
			ignData.TrackerDisabled = Visibility.Visible;
		}
		return ignData;
	}

	private static async Task<IdentityData> GetAgentInfoAsync(Guid agentid)
	{
		IdentityData identityData = new IdentityData();
		if (agentid != Guid.Empty)
		{
			identityData.Image = new Uri(Constants.LocalAppDataPath + $"\\ValAPI\\agentsimg\\{agentid}.png");
			JsonSerializer.Deserialize<Dictionary<Guid, string>>(await File.ReadAllTextAsync(Constants.LocalAppDataPath + "\\ValAPI\\agents.txt").ConfigureAwait(continueOnCapturedContext: false)).TryGetValue(agentid, out var value);
			identityData.Name = value;
		}
		else
		{
			Constants.Log.Error("GetAgentInfoAsync Failed: AgentID is empty");
			identityData.Image = null;
			identityData.Name = "";
		}
		return identityData;
	}

	private static async Task<IdentityData> GetCardAsync(Guid cardid, sbyte index)
	{
		if (cardid != Guid.Empty)
		{
			Dictionary<Guid, ValNameImage> dictionary = JsonSerializer.Deserialize<Dictionary<Guid, ValNameImage>>(await File.ReadAllTextAsync(Constants.LocalAppDataPath + "\\ValAPI\\cards.txt").ConfigureAwait(continueOnCapturedContext: false));
			if (dictionary != null && dictionary.TryGetValue(cardid, out var value))
			{
				return new IdentityData
				{
					Image = value.Image,
					Name = Resources.Player + " " + (index + 1)
				};
			}
		}
		Constants.Log.Error("GetCardAsync Failed: CardID is empty or missing");
		return new IdentityData
		{
			Name = Resources.Player + " " + (index + 1)
		};
	}

	private static async Task<MatchLoadoutsResponse> FetchMatchLoadoutsAsync()
	{
		RestResponse restResponse = await Login.DoCachedRequestAsync(Method.Get, $"https://glz-{Constants.Shard}-1.{Constants.Region}.a.pvp.net/core-game/v1/matches/{Matchid}/loadouts", addRiotAuth: true, bypassCache: true).ConfigureAwait(continueOnCapturedContext: false);
		if (restResponse.IsSuccessful && !string.IsNullOrEmpty(restResponse.Content))
		{
			try
			{
				return JsonSerializer.Deserialize<MatchLoadoutsResponse>(restResponse.Content);
			}
			catch (Exception ex)
			{
				Constants.Log.Error("FetchMatchLoadoutsAsync Parse Failed: {e}", ex);
			}
		}
		Constants.Log.Error("FetchMatchLoadoutsAsync Failed: {e}", restResponse.ErrorException);
		return null;
	}

	private static async Task<PreMatchLoadoutsResponse> FetchPreMatchLoadoutsAsync()
	{
		RestResponse response = await Login.DoCachedRequestAsync(Method.Get, $"https://glz-{Constants.Shard}-1.{Constants.Region}.a.pvp.net/pregame/v1/matches/{Matchid}/loadouts", addRiotAuth: true, bypassCache: true).ConfigureAwait(continueOnCapturedContext: false);
		if (response.IsSuccessful && !string.IsNullOrEmpty(response.Content))
		{
			try
			{
				return JsonSerializer.Deserialize<PreMatchLoadoutsResponse>(response.Content);
			}
			catch (Exception ex)
			{
				Constants.Log.Error("FetchPreMatchLoadoutsAsync Parse Failed: {e}", ex);
			}
		}
		Constants.Log.Error("FetchPreMatchLoadoutsAsync Failed: {e}", response.ErrorException);
		return null;
	}

	private static async Task<SkinData> ResolveMatchSkinInfoAsync(MatchLoadoutsResponse parsed, sbyte playerno, Guid cardid, Guid puuid)
	{
		if (parsed?.Loadouts != null && parsed.Loadouts.Length > 0)
		{
			LoadoutLoadout loadout = null;
			if (puuid != Guid.Empty)
			{
				loadout = parsed.Loadouts.FirstOrDefault((LoadoutElement l) => l != null && l.Subject == puuid)?.Loadout;
			}
			if (loadout == null && !parsed.Loadouts.Any((LoadoutElement l) => l != null && l.Subject != Guid.Empty) && playerno >= 0 && playerno < parsed.Loadouts.Length)
			{
				loadout = parsed.Loadouts[playerno]?.Loadout;
			}
			if (loadout != null)
			{
				return await GetSkinInfoAsync(loadout, cardid).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		if (puuid == Constants.Ppuuid)
		{
			return await GetPlayerLoadoutAsync(puuid, cardid).ConfigureAwait(continueOnCapturedContext: false);
		}
		return await BuildSkinDataAsync(cardid, null, null, null).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task<SkinData> ResolvePreSkinInfoAsync(PreMatchLoadoutsResponse parsed, sbyte playerno, Guid cardid, Guid puuid)
	{
		if (parsed?.Loadouts != null && parsed.Loadouts.Length > 0)
		{
			LoadoutLoadout loadout = null;
			if (puuid != Guid.Empty)
			{
				loadout = parsed.Loadouts.FirstOrDefault((LoadoutLoadout l) => l != null && l.Subject == puuid);
			}
			if (loadout == null && !parsed.Loadouts.Any((LoadoutLoadout l) => l != null && l.Subject != Guid.Empty) && playerno >= 0 && playerno < parsed.Loadouts.Length)
			{
				loadout = parsed.Loadouts[playerno];
			}
			if (loadout != null)
			{
				return await GetSkinInfoAsync(loadout, cardid).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		if (puuid == Constants.Ppuuid)
		{
			return await GetPlayerLoadoutAsync(puuid, cardid).ConfigureAwait(continueOnCapturedContext: false);
		}
		return await BuildSkinDataAsync(cardid, null, null, null).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task<SkinData> GetPlayerLoadoutAsync(Guid puuid, Guid fallbackCardId)
	{
		if (puuid == Constants.Ppuuid && puuid != Guid.Empty && !string.IsNullOrEmpty(Constants.Region))
		{
			RestResponse response = await Login.DoCachedRequestAsync(Method.Get, $"https://pd.{Constants.Region}.a.pvp.net/personalization/v3/players/{puuid}/playerloadout", addRiotAuth: true, bypassCache: true).ConfigureAwait(continueOnCapturedContext: false);
			if (response.IsSuccessful && !string.IsNullOrEmpty(response.Content))
			{
				try
				{
					PlayerLoadoutResponse loadout = JsonSerializer.Deserialize<PlayerLoadoutResponse>(response.Content);
					if (loadout != null)
					{
						Guid cardId = (loadout.Identity != null && loadout.Identity.PlayerCardId != Guid.Empty) ? loadout.Identity.PlayerCardId : fallbackCardId;
						Dictionary<string, Guid> chromas = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
						Dictionary<string, Guid> skinIds = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
						if (loadout.Guns != null)
						{
							foreach (PlayerLoadoutGun gun in loadout.Guns)
							{
								string key = gun.Id.ToString();
								if (gun.ChromaId != Guid.Empty)
								{
									chromas[key] = gun.ChromaId;
								}
								if (gun.SkinId != Guid.Empty)
								{
									skinIds[key] = gun.SkinId;
								}
							}
						}
						List<Guid> expressions = new List<Guid>();
						if (loadout.ActiveExpressions != null)
						{
							foreach (AesSelection sel in loadout.ActiveExpressions)
							{
								if (sel != null && sel.AssetId != Guid.Empty)
								{
									expressions.Add(sel.AssetId);
								}
							}
						}
						if (loadout.Expressions?.AesSelections != null)
						{
							foreach (AesSelection sel in loadout.Expressions.AesSelections)
							{
								if (sel != null && sel.AssetId != Guid.Empty)
								{
									expressions.Add(sel.AssetId);
								}
							}
						}
						if (loadout.Sprays != null)
						{
							foreach (PlayerLoadoutSpray sp in loadout.Sprays)
							{
								if (sp != null && sp.SprayId != Guid.Empty)
								{
									expressions.Add(sp.SprayId);
								}
							}
						}
						return await BuildSkinDataAsync(cardId, chromas, skinIds, expressions).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
				catch (Exception ex)
				{
					Constants.Log.Error("GetPlayerLoadoutAsync Parse Failed: {e}", ex);
				}
			}
		}
		return await BuildSkinDataAsync(fallbackCardId, null, null, null).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task<SkinData> GetSkinInfoAsync(LoadoutLoadout loadout, Guid cardid)
	{
		Dictionary<string, Guid> chromas = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, Guid> skinIds = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
		if (loadout?.Items != null)
		{
			foreach (KeyValuePair<string, ItemValue> kvp in loadout.Items)
			{
				if (kvp.Value?.Sockets == null)
				{
					continue;
				}
				if (kvp.Value.Sockets.TryGetValue("3ad1b2b2-acdb-4524-852f-954a76ddae0a", out Socket chromaSocket) && chromaSocket?.Item != null && chromaSocket.Item.Id != Guid.Empty)
				{
					chromas[kvp.Key] = chromaSocket.Item.Id;
				}
				if (kvp.Value.Sockets.TryGetValue("bcef87d6-209b-46c6-8b19-fbe40bd95abc", out Socket skinSocket) && skinSocket?.Item != null && skinSocket.Item.Id != Guid.Empty)
				{
					skinIds[kvp.Key] = skinSocket.Item.Id;
				}
			}
		}
		List<Guid> expressions = new List<Guid>();
		if (loadout?.ActiveExpressions != null)
		{
			foreach (AesSelection sel in loadout.ActiveExpressions)
			{
				if (sel != null && sel.AssetId != Guid.Empty)
				{
					expressions.Add(sel.AssetId);
				}
			}
		}
		if (loadout?.Expressions?.AesSelections != null)
		{
			foreach (AesSelection sel in loadout.Expressions.AesSelections)
			{
				if (sel != null && sel.AssetId != Guid.Empty)
				{
					expressions.Add(sel.AssetId);
				}
			}
		}
		if (loadout?.Sprays?.SpraySelections != null)
		{
			foreach (SpraySelection sp in loadout.Sprays.SpraySelections)
			{
				if (sp != null && sp.SprayId != Guid.Empty)
				{
					expressions.Add(sp.SprayId);
				}
			}
		}
		return await BuildSkinDataAsync(cardid, chromas, skinIds, expressions).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task<T> ReadJsonFileSafeAsync<T>(string relativePath) where T : class
	{
		string path = Constants.LocalAppDataPath + relativePath;
		if (!File.Exists(path))
		{
			return null;
		}
		try
		{
			return JsonSerializer.Deserialize<T>(await File.ReadAllTextAsync(path).ConfigureAwait(continueOnCapturedContext: false));
		}
		catch
		{
			return null;
		}
	}

	private static async Task<SkinData> BuildSkinDataAsync(Guid cardid, Dictionary<string, Guid> chromas, Dictionary<string, Guid> skinIds, IEnumerable<Guid> expressionAssetIds)
	{
		await ValApi.EnsureUpdatedAsync().ConfigureAwait(continueOnCapturedContext: false);
		Dictionary<Guid, ValNameImage> skins = await ReadJsonFileSafeAsync<Dictionary<Guid, ValNameImage>>("\\ValAPI\\skinchromas.txt").ConfigureAwait(continueOnCapturedContext: false);
		Dictionary<Guid, ValNameImage> weaponSkins = await ReadJsonFileSafeAsync<Dictionary<Guid, ValNameImage>>("\\ValAPI\\weaponskins.txt").ConfigureAwait(continueOnCapturedContext: false);
		Dictionary<Guid, ValCard> cards = await ReadJsonFileSafeAsync<Dictionary<Guid, ValCard>>("\\ValAPI\\cards.txt").ConfigureAwait(continueOnCapturedContext: false);
		Dictionary<Guid, ValNameImage> sprays = await ReadJsonFileSafeAsync<Dictionary<Guid, ValNameImage>>("\\ValAPI\\sprays.txt").ConfigureAwait(continueOnCapturedContext: false);
		Dictionary<Guid, ValNameImage> flex = await ReadJsonFileSafeAsync<Dictionary<Guid, ValNameImage>>("\\ValAPI\\flex.txt").ConfigureAwait(continueOnCapturedContext: false);

		ValCard card = null;
		cards?.TryGetValue(cardid, out card);

		List<ValNameImage> resolvedExpressions = new List<ValNameImage>(4);
		HashSet<Guid> seenExpressionIds = new HashSet<Guid>();
		if (expressionAssetIds != null)
		{
			foreach (Guid id in expressionAssetIds)
			{
				if (resolvedExpressions.Count >= 4)
				{
					break;
				}
				if (id == Guid.Empty || !seenExpressionIds.Add(id))
				{
					continue;
				}
				ValNameImage match = null;
				if (sprays != null && sprays.TryGetValue(id, out ValNameImage sp))
				{
					match = sp;
				}
				else if (flex != null && flex.TryGetValue(id, out ValNameImage fl))
				{
					match = fl;
				}
				if (match != null)
				{
					resolvedExpressions.Add(match);
				}
			}
		}

		ValNameImage ResolveWeapon(string weaponId)
		{
			if (chromas != null && chromas.TryGetValue(weaponId, out Guid chromaId) && skins != null && skins.TryGetValue(chromaId, out ValNameImage chromaItem))
			{
				return chromaItem;
			}
			if (skinIds != null && skinIds.TryGetValue(weaponId, out Guid skinId) && weaponSkins != null && weaponSkins.TryGetValue(skinId, out ValNameImage skinItem))
			{
				return skinItem;
			}
			return null;
		}

		ValNameImage s1 = resolvedExpressions.Count > 0 ? resolvedExpressions[0] : null;
		ValNameImage s2 = resolvedExpressions.Count > 1 ? resolvedExpressions[1] : null;
		ValNameImage s3 = resolvedExpressions.Count > 2 ? resolvedExpressions[2] : null;
		ValNameImage s4 = resolvedExpressions.Count > 3 ? resolvedExpressions[3] : null;

		ValNameImage classic = ResolveWeapon("29a0cfab-485b-f5d5-779a-b59f85e204a8");
		ValNameImage shorty = ResolveWeapon("42da8ccc-40d5-affc-beec-15aa47b42eda");
		ValNameImage frenzy = ResolveWeapon("44d4e95c-4157-0037-81b2-17841bf2e8e3");
		ValNameImage ghost = ResolveWeapon("1baa85b4-4c70-1284-64bb-6481dfc3bb4e");
		ValNameImage bandit = ResolveWeapon("410b2e0b-4ceb-1321-1727-20858f7f3477");
		ValNameImage sheriff = ResolveWeapon("e336c6b8-418d-9340-d77f-7a9e4cfe0702");
		ValNameImage stinger = ResolveWeapon("f7e1b454-4ad4-1063-ec0a-159e56b58941");
		ValNameImage spectre = ResolveWeapon("462080d1-4035-2937-7c09-27aa2a5c27a7");
		ValNameImage bucky = ResolveWeapon("910be174-449b-c412-ab22-d0873436b21b");
		ValNameImage judge = ResolveWeapon("ec845bf4-4f79-ddda-a3da-0db3774b2794");
		ValNameImage bulldog = ResolveWeapon("ae3de142-4d85-2547-dd26-4e90bed35cf7");
		ValNameImage guardian = ResolveWeapon("4ade7faa-4cf1-8376-95ef-39884480959b");
		ValNameImage phantom = ResolveWeapon("ee8e8d15-496b-07ac-e5f6-8fae5d4c7b1a");
		ValNameImage vandal = ResolveWeapon("9c82e19d-4575-0200-1a81-3eacf00cf872");
		ValNameImage warden = ResolveWeapon("8db0a1bf-4a50-832a-4566-faaaa6d250ca");
		ValNameImage marshal = ResolveWeapon("c4883e50-4494-202c-3ec3-6b8a9284f00b");
		ValNameImage outlaw = ResolveWeapon("5f0aaf7a-4289-3998-d5ff-eb9a5cf7ef5c");
		ValNameImage op = ResolveWeapon("a03b24d3-4319-996d-0f8c-94bbfba1dfc7");
		ValNameImage ares = ResolveWeapon("55d8a0f4-4274-ca67-fe2c-06ab45efdf58");
		ValNameImage odin = ResolveWeapon("63e6c2b6-4a8e-869c-3d4c-e38355226584");
		ValNameImage melee = ResolveWeapon("2f59173c-4bed-b6c3-2191-dea9b58be9c7");

		bool hasAnyLoadout = (chromas != null && chromas.Count > 0) || (skinIds != null && skinIds.Count > 0) || resolvedExpressions.Count > 0;

		return new SkinData
		{
			LoadoutUnavailableVisibility = hasAnyLoadout ? Visibility.Collapsed : Visibility.Visible,
			CardImage = card?.Image,
			LargeCardImage = card?.FullImage,
			CardName = card?.Name ?? "",
			Spray1Image = s1?.Image,
			Spray1Name = s1?.Name ?? "",
			Spray2Image = s2?.Image,
			Spray2Name = s2?.Name ?? "",
			Spray3Image = s3?.Image,
			Spray3Name = s3?.Name ?? "",
			Spray4Image = s4?.Image,
			Spray4Name = s4?.Name ?? "",
			ClassicImage = classic?.Image,
			ClassicName = classic?.Name ?? "",
			ShortyImage = shorty?.Image,
			ShortyName = shorty?.Name ?? "",
			FrenzyImage = frenzy?.Image,
			FrenzyName = frenzy?.Name ?? "",
			GhostImage = ghost?.Image,
			GhostName = ghost?.Name ?? "",
			BanditImage = bandit?.Image,
			BanditName = bandit?.Name ?? "",
			SheriffImage = sheriff?.Image,
			SheriffName = sheriff?.Name ?? "",
			StingerImage = stinger?.Image,
			StingerName = stinger?.Name ?? "",
			SpectreImage = spectre?.Image,
			SpectreName = spectre?.Name ?? "",
			BuckyImage = bucky?.Image,
			BuckyName = bucky?.Name ?? "",
			JudgeImage = judge?.Image,
			JudgeName = judge?.Name ?? "",
			BulldogImage = bulldog?.Image,
			BulldogName = bulldog?.Name ?? "",
			GuardianImage = guardian?.Image,
			GuardianName = guardian?.Name ?? "",
			PhantomImage = phantom?.Image,
			PhantomName = phantom?.Name ?? "",
			VandalImage = vandal?.Image,
			VandalName = vandal?.Name ?? "",
			WardenImage = warden?.Image,
			WardenName = warden?.Name ?? "",
			MarshalImage = marshal?.Image,
			MarshalName = marshal?.Name ?? "",
			OutlawImage = outlaw?.Image,
			OutlawName = outlaw?.Name ?? "",
			OperatorImage = op?.Image,
			OperatorName = op?.Name ?? "",
			AresImage = ares?.Image,
			AresName = ares?.Name ?? "",
			OdinImage = odin?.Image,
			OdinName = odin?.Name ?? "",
			MeleeImage = melee?.Image,
			MeleeName = melee?.Name ?? ""
		};
	}

	public static async Task<MatchHistoryData> GetMatchHistoryAsync(Guid puuid)
	{
		MatchHistoryData history = new MatchHistoryData
		{
			PreviousGameColour = "#7f7f7f",
			PreviouspreviousGameColour = "#7f7f7f",
			PreviouspreviouspreviousGameColour = "#7f7f7f"
		};
		try
		{
			if (puuid != Guid.Empty)
			{
				RestResponse restResponse = await Login.DoCachedRequestAsync(Method.Get, $"https://pd.{Constants.Region}.a.pvp.net/mmr/v1/players/{puuid}/competitiveupdates?queue=competitive", addRiotAuth: true, bypassCache: true).ConfigureAwait(continueOnCapturedContext: false);
				if (!restResponse.IsSuccessful)
				{
					Constants.Log.Error("GetMatchHistoryAsync request failed: {e}", restResponse.ErrorException);
					return history;
				}
				JsonSerializerOptions options = new JsonSerializerOptions
				{
					DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault
				};
				CompetitiveUpdatesResponse competitiveUpdatesResponse = JsonSerializer.Deserialize<CompetitiveUpdatesResponse>(restResponse.Content, options);
				if (competitiveUpdatesResponse != null && competitiveUpdatesResponse.Matches != null && competitiveUpdatesResponse.Matches.Length != 0)
				{
					history.RankProgress = competitiveUpdatesResponse.Matches[0].RankedRatingAfterUpdate;
					int rankedRatingEarned = competitiveUpdatesResponse.Matches[0].RankedRatingEarned;
					history.PreviousGame = Math.Abs(rankedRatingEarned);
					string previousGameColour = ((rankedRatingEarned > 0) ? "#32e2b2" : ((rankedRatingEarned >= 0) ? "#7f7f7f" : "#ff4654"));
					history.PreviousGameColour = previousGameColour;
				}
				if (competitiveUpdatesResponse != null && competitiveUpdatesResponse.Matches != null && competitiveUpdatesResponse.Matches.Length > 1)
				{
					int rankedRatingEarned2 = competitiveUpdatesResponse.Matches[1].RankedRatingEarned;
					history.PreviouspreviousGame = Math.Abs(rankedRatingEarned2);
					string previousGameColour = ((rankedRatingEarned2 > 0) ? "#32e2b2" : ((rankedRatingEarned2 >= 0) ? "#7f7f7f" : "#ff4654"));
					history.PreviouspreviousGameColour = previousGameColour;
				}
				if (competitiveUpdatesResponse != null && competitiveUpdatesResponse.Matches != null && competitiveUpdatesResponse.Matches.Length > 2)
				{
					int rankedRatingEarned3 = competitiveUpdatesResponse.Matches[2].RankedRatingEarned;
					history.PreviouspreviouspreviousGame = Math.Abs(rankedRatingEarned3);
					string previousGameColour = ((rankedRatingEarned3 > 0) ? "#32e2b2" : ((rankedRatingEarned3 >= 0) ? "#7f7f7f" : "#ff4654"));
					history.PreviouspreviouspreviousGameColour = previousGameColour;
				}

				List<Guid> matchIds = competitiveUpdatesResponse?.Matches?.Where((CompetitiveUpdates m) => m.MatchId != Guid.Empty).Take(3).Select((CompetitiveUpdates m) => m.MatchId).ToList() ?? new List<Guid>();
				if (matchIds.Count == 0)
				{
					RestResponse histResp = await Login.DoCachedRequestAsync(Method.Get, $"https://pd.{Constants.Region}.a.pvp.net/match-history/v1/history/{puuid}?startIndex=0&endIndex=3", addRiotAuth: true, bypassCache: true).ConfigureAwait(continueOnCapturedContext: false);
					if (histResp.IsSuccessful && !string.IsNullOrEmpty(histResp.Content))
					{
						MatchHistoryResponse mh = JsonSerializer.Deserialize<MatchHistoryResponse>(histResp.Content, options);
						if (mh?.History != null)
						{
							matchIds = mh.History.Where((MatchHistoryEntry h) => h.MatchId != Guid.Empty).Take(3).Select((MatchHistoryEntry h) => h.MatchId).ToList();
						}
					}
				}
				if (matchIds.Count > 0)
				{
					await PopulateKdaAsync(puuid, matchIds, history).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			else
			{
				Constants.Log.Error("GetMatchHistoryAsync: Puuid is null");
			}
		}
		catch (Exception propertyValue)
		{
			Constants.Log.Error("GetMatchHistoryAsync failed: {e}", propertyValue);
		}
		return history;
	}

	private static async Task PopulateKdaAsync(Guid puuid, List<Guid> matchIds, MatchHistoryData history)
	{
		try
		{
			Task<MatchDetailStats>[] tasks = matchIds.Select(async delegate(Guid matchId)
			{
				RestResponse resp = await Login.DoCachedRequestAsync(Method.Get, $"https://pd.{Constants.Region}.a.pvp.net/match-details/v1/matches/{matchId}", addRiotAuth: true).ConfigureAwait(continueOnCapturedContext: false);
				if (!resp.IsSuccessful || string.IsNullOrEmpty(resp.Content))
				{
					return null;
				}
				MatchDetailsResponse details = JsonSerializer.Deserialize<MatchDetailsResponse>(resp.Content);
				return details?.Players?.FirstOrDefault((MatchDetailPlayer p) => p.Subject == puuid)?.Stats;
			}).ToArray();
			MatchDetailStats[] results = await Task.WhenAll(tasks).ConfigureAwait(continueOnCapturedContext: false);
			List<MatchDetailStats> valid = results.Where((MatchDetailStats s) => s != null).ToList();
			if (valid.Count == 0)
			{
				return;
			}
			int totalK = valid.Sum((MatchDetailStats s) => s.Kills);
			int totalD = valid.Sum((MatchDetailStats s) => s.Deaths);
			int totalA = valid.Sum((MatchDetailStats s) => s.Assists);
			double avgK = (double)totalK / valid.Count;
			double avgD = (double)totalD / valid.Count;
			double avgA = (double)totalA / valid.Count;
			double kd = (totalD > 0) ? ((double)totalK / totalD) : totalK;
			double kda = (totalD > 0) ? ((double)(totalK + totalA) / totalD) : (totalK + totalA);
			history.KdaText = $"{kda:0.00} KDA";
			history.KdaDetailText = $"{avgK:0.#}/{avgD:0.#}/{avgA:0.#}";
			history.KdaColour = (kd >= 1.0) ? "#32e2b2" : "#ff4654";
			StringBuilder sb = new StringBuilder();
			sb.Append($"Last {valid.Count} Match{(valid.Count > 1 ? "es" : "")} Avg: {avgK:0.#} / {avgD:0.#} / {avgA:0.#}");
			sb.Append($"\nK/D: {kd:0.00}  |  KDA: {kda:0.00}");
			for (int i = 0; i < valid.Count; i++)
			{
				sb.Append($"\nMatch {i + 1}: {valid[i].Kills}/{valid[i].Deaths}/{valid[i].Assists}");
			}
			history.KdaTooltip = sb.ToString();
			history.HasKda = Visibility.Visible;
		}
		catch (Exception ex)
		{
			Constants.Log.Error("PopulateKdaAsync failed: {e}", ex);
		}
	}

	private static async Task<RankData> GetPlayerHistoryAsync(Guid puuid, SeasonData seasonData)
	{
		RankData rankData = new RankData();
		if (puuid != Guid.Empty)
		{
			RestResponse restResponse = await Login.DoCachedRequestAsync(Method.Get, $"https://pd.{Constants.Region}.a.pvp.net/mmr/v1/players/{puuid}", addRiotAuth: true, bypassCache: true).ConfigureAwait(continueOnCapturedContext: false);
			if (!restResponse.IsSuccessful && restResponse.Content != null)
			{
				Constants.Log.Error("GetPlayerHistoryAsync Failed: {e}", restResponse.ErrorException);
				return rankData;
			}
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault
			};
			MmrResponse mmrResponse = JsonSerializer.Deserialize<MmrResponse>(restResponse.Content, options);
			int rank;
			try
			{
				if (mmrResponse.QueueSkills.Competitive.SeasonalInfoBySeasonId.Act.TryGetValue(seasonData.CurrentSeason.ToString(), out var value))
				{
					ActInfo actInfo = value.Deserialize<ActInfo>();
					rank = actInfo.CompetitiveTier;
					if (rank == 1 || rank == 2)
					{
						rank = 0;
					}
				}
				else
				{
					rank = 0;
				}
			}
			catch (Exception)
			{
				rank = 0;
			}
			int prank;
			try
			{
				if (mmrResponse.QueueSkills.Competitive.SeasonalInfoBySeasonId.Act.TryGetValue(seasonData.PreviousSeason.ToString(), out var value2))
				{
					ActInfo actInfo2 = value2.Deserialize<ActInfo>();
					int competitiveTier = actInfo2.CompetitiveTier;
					prank = ((competitiveTier <= 20) ? (((uint)(competitiveTier - 1) > 1u) ? actInfo2.CompetitiveTier : 0) : ((!Constants.BeforeAscendantSeasons.Contains(seasonData.PreviousSeason)) ? actInfo2.CompetitiveTier : (actInfo2.CompetitiveTier + 3)));
				}
				else
				{
					prank = 0;
				}
			}
			catch (Exception)
			{
				prank = 0;
			}
			int pprank;
			try
			{
				if (mmrResponse.QueueSkills.Competitive.SeasonalInfoBySeasonId.Act.TryGetValue(seasonData.PreviouspreviousSeason.ToString(), out var value3))
				{
					ActInfo actInfo3 = value3.Deserialize<ActInfo>();
					int competitiveTier = actInfo3.CompetitiveTier;
					pprank = ((competitiveTier <= 20) ? (((uint)(competitiveTier - 1) > 1u) ? actInfo3.CompetitiveTier : 0) : ((!Constants.BeforeAscendantSeasons.Contains(seasonData.PreviouspreviousSeason)) ? actInfo3.CompetitiveTier : (actInfo3.CompetitiveTier + 3)));
				}
				else
				{
					pprank = 0;
				}
			}
			catch (Exception)
			{
				pprank = 0;
			}
			int ppprank;
			try
			{
				if (mmrResponse.QueueSkills.Competitive.SeasonalInfoBySeasonId.Act.TryGetValue(seasonData.PreviouspreviouspreviousSeason.ToString(), out var value4))
				{
					ActInfo actInfo4 = value4.Deserialize<ActInfo>();
					int competitiveTier = actInfo4.CompetitiveTier;
					ppprank = ((competitiveTier <= 20) ? (((uint)(competitiveTier - 1) > 1u) ? actInfo4.CompetitiveTier : 0) : ((!Constants.BeforeAscendantSeasons.Contains(seasonData.PreviouspreviouspreviousSeason)) ? actInfo4.CompetitiveTier : (actInfo4.CompetitiveTier + 3)));
				}
				else
				{
					ppprank = 0;
				}
			}
			catch (Exception)
			{
				ppprank = 0;
			}
			if (rank >= 24)
			{
				RestResponse restResponse2 = await Login.DoCachedRequestAsync(Method.Get, $"https://pd.{Constants.Shard}.a.pvp.net/mmr/v1/leaderboards/affinity/{Constants.Region}/queue/competitive/season/{seasonData.CurrentSeason}?startIndex=0&size=0", addRiotAuth: true).ConfigureAwait(continueOnCapturedContext: false);
				if (restResponse2.Content != null && restResponse2.IsSuccessful)
				{
					LeaderboardsResponse leaderboardsResponse = JsonSerializer.Deserialize<LeaderboardsResponse>(restResponse2.Content);
					try
					{
						rankData.MaxRr = leaderboardsResponse.TierDetails[rank.ToString()].RankedRatingThreshold;
					}
					catch (Exception propertyValue)
					{
						Constants.Log.Error("GetPlayerHistoryAsync Failed; leaderboardcontent error: {e}", propertyValue);
					}
				}
				else
				{
					Constants.Log.Error("GetPlayerHistoryAsync Failed; leaderboardResponse error: {e}", restResponse2.ErrorException);
				}
			}
			try
			{
				Dictionary<int, string>? dictionary = JsonSerializer.Deserialize<Dictionary<int, string>>(await File.ReadAllTextAsync(Constants.LocalAppDataPath + "\\ValAPI\\competitivetiers.txt").ConfigureAwait(continueOnCapturedContext: false));
				dictionary.TryGetValue(rank, out var value5);
				rankData.RankImage = new Uri(Constants.LocalAppDataPath + $"\\ValAPI\\ranksimg\\{rank}.png");
				rankData.RankName = value5;
				dictionary.TryGetValue(prank, out var value6);
				rankData.PreviousrankImage = new Uri(Constants.LocalAppDataPath + $"\\ValAPI\\ranksimg\\{prank}.png");
				rankData.PreviousrankName = value6;
				dictionary.TryGetValue(pprank, out var value7);
				rankData.PreviouspreviousrankImage = new Uri(Constants.LocalAppDataPath + $"\\ValAPI\\ranksimg\\{pprank}.png");
				rankData.PreviouspreviousrankName = value7;
				dictionary.TryGetValue(ppprank, out var value8);
				rankData.PreviouspreviouspreviousrankImage = new Uri(Constants.LocalAppDataPath + $"\\ValAPI\\ranksimg\\{ppprank}.png");
				rankData.PreviouspreviouspreviousrankName = value8;
			}
			catch (Exception propertyValue2)
			{
				Constants.Log.Error("GetPlayerHistoryAsync Failed; rank dictionary error: {e}", propertyValue2);
			}
		}
		else
		{
			Constants.Log.Error("GetPlayerHistoryAsync Failed: PUUID is empty");
		}
		return rankData;
	}

	private static async Task<SeasonData> GetSeasonsAsync()
	{
		SeasonData seasonData = new SeasonData();
		try
		{
			RestClient client = new RestClient("https://shared." + Constants.Region + ".a.pvp.net/content-service/v3/content");
			RestRequest request = Login.AddRiotHeaders(new RestRequest());
			client.UseSystemTextJson(new JsonSerializerOptions
			{
				DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault
			});
			RestResponse<ContentResponse> restResponse = await client.ExecuteGetAsync<ContentResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
			if (!restResponse.IsSuccessful || restResponse.Data?.Seasons == null)
			{
				Constants.Log.Error("GetSeasonsAsync Failed: {e}", restResponse.ErrorException);
				return seasonData;
			}
			DateTimeOffset result;
			List<Event> list = (from s in restResponse.Data.Seasons
				where s.Type == "act"
				orderby (!DateTimeOffset.TryParse(s.StartTime, out result)) ? DateTimeOffset.MinValue : result descending
				select s).ToList();
			int num = list.FindIndex((Event s) => s.IsActive);
			if (num < 0)
			{
				num = 0;
			}
			if (num < list.Count)
			{
				seasonData.CurrentSeason = list[num].Id;
			}
			if (num + 1 < list.Count)
			{
				seasonData.PreviousSeason = list[num + 1].Id;
			}
			if (num + 2 < list.Count)
			{
				seasonData.PreviouspreviousSeason = list[num + 2].Id;
			}
			if (num + 3 < list.Count)
			{
				seasonData.PreviouspreviouspreviousSeason = list[num + 3].Id;
			}
		}
		catch (Exception propertyValue)
		{
			Constants.Log.Error("GetSeasonsAsync Failed: {Exception}", propertyValue);
		}
		return seasonData;
	}

	private static async Task<Uri> TrackerAsync(string username)
	{
		try
		{
			if (!string.IsNullOrEmpty(username))
			{
				string text = Uri.EscapeDataString(username);
				Uri url = new Uri("https://tracker.gg/valorant/profile/riot/" + text);
				if ((short)(await Login.DoCachedRequestAsync(Method.Get, url.ToString(), addRiotAuth: false).ConfigureAwait(continueOnCapturedContext: false)).StatusCode == 200)
				{
					return url;
				}
			}
		}
		catch (Exception propertyValue)
		{
			Constants.Log.Error("TrackerAsync Failed: {Exception}", propertyValue);
		}
		return null;
	}

	private static async Task<PresencesResponse> GetPresencesAsync()
	{
		RestClient client = new RestClient(new RestClientOptions("https://127.0.0.1:" + Constants.Port + "/chat/v4/presences")
		{
			RemoteCertificateValidationCallback = (object sender, X509Certificate? certificate, X509Chain? chain, SslPolicyErrors sslPolicyErrors) => true
		});
		string text;
		try
		{
			text = Convert.ToBase64String(Encoding.UTF8.GetBytes("riot:" + Constants.LPassword));
		}
		catch (Exception propertyValue)
		{
			Constants.Log.Error("GetPresencesAsync Failed; To Base 64 failed: {Exception}", propertyValue);
			return null;
		}
		RestRequest request = new RestRequest().AddHeader("Authorization", "Basic " + text).AddHeader("X-Riot-ClientPlatform", "ew0KCSJwbGF0Zm9ybVR5cGUiOiAiUEMiLA0KCSJwbGF0Zm9ybU9TIjogIldpbmRvd3MiLA0KCSJwbGF0Zm9ybU9TVmVyc2lvbiI6ICIxMC4wLjE5MDQyLjEuMjU2LjY0Yml0IiwNCgkicGxhdGZvcm1DaGlwc2V0IjogIlVua25vd24iDQp9").AddHeader("X-Riot-ClientVersion", Constants.Version);
		client.UseSystemTextJson(new JsonSerializerOptions
		{
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault
		});
		RestResponse<PresencesResponse> restResponse = await client.ExecuteGetAsync<PresencesResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		if (restResponse.IsSuccessful)
		{
			return restResponse.Data;
		}
		Constants.Log.Error("GetPresencesAsync Failed: {e}. Presences: {presences}", restResponse.ErrorException, restResponse.Data);
		return null;
	}

	private async Task<PlayerUIData> GetPresenceInfoAsync(Guid puuid, PresencesResponse presences)
	{
		PlayerUIData playerUiData = new PlayerUIData
		{
			BackgroundColour = "#252A40",
			Puuid = puuid
		};
		Presence[] presences2 = presences.Presences;
		foreach (Presence presence in presences2)
		{
			try
			{
				if (presence.Puuid != puuid || presence.Product != "valorant" || string.IsNullOrEmpty(presence.Private))
				{
					continue;
				}
				PresencesPrivate presencesPrivate = JsonSerializer.Deserialize<PresencesPrivate>(Encoding.UTF8.GetString(Convert.FromBase64String(presence.Private)));
				if (presencesPrivate == null)
				{
					break;
				}
				Guid partyId = presencesPrivate.PartyPresenceData?.PartyId ?? presencesPrivate.PartyId;
				string matchMap = presencesPrivate.MatchPresenceData?.MatchMap ?? presencesPrivate.MatchMap ?? "";
				string provisioningFlow = presencesPrivate.MatchPresenceData?.ProvisioningFlow ?? presencesPrivate.ProvisioningFlow;
				string queueId = presencesPrivate.MatchPresenceData?.QueueId ?? presencesPrivate.QueueId;
				string sessionLoopState = presencesPrivate.MatchPresenceData?.SessionLoopState ?? presencesPrivate.SessionLoopState;
				playerUiData.PartyUuid = partyId;
				if (!(puuid == Constants.Ppuuid))
				{
					break;
				}
				Dictionary<string, ValMap> dictionary = JsonSerializer.Deserialize<Dictionary<string, ValMap>>(await File.ReadAllTextAsync(Constants.LocalAppDataPath + "\\ValAPI\\maps.txt").ConfigureAwait(continueOnCapturedContext: false));
				if (dictionary != null && !string.IsNullOrEmpty(matchMap) && dictionary.TryGetValue(matchMap, out var value) && value != null)
				{
					MatchInfo.Map = value.Name;
					MatchInfo.MapImage = new Uri(Constants.LocalAppDataPath + $"\\ValAPI\\mapsimg\\{value.UUID}.png");
				}
				playerUiData.BackgroundColour = "#181E34";
				Constants.PPartyId = partyId;
				if (provisioningFlow == "CustomGame")
				{
					MatchInfo.GameMode = "Custom";
					MatchInfo.GameModeImage = new Uri(Constants.LocalAppDataPath + "\\ValAPI\\gamemodeimg\\96bd3920-4f36-d026-2b28-c683eb0bcac5.png");
				}
				else
				{
					if (string.IsNullOrEmpty(queueId))
					{
						break;
					}
					TextInfo textInfo = new CultureInfo("en-US", useUserOverride: false).TextInfo;
					string text = "";
					Guid gameModeId = Guid.Parse("96bd3920-4f36-d026-2b28-c683eb0bcac5");
					QueueId = queueId;
					Status = sessionLoopState;
					switch (queueId)
					{
					case "competitive":
						text = "Competitive";
						break;
					case "unrated":
						text = "Unrated";
						break;
					case "deathmatch":
						gameModeId = Guid.Parse("a8790ec5-4237-f2f0-e93b-08a8e89865b2");
						break;
					case "spikerush":
						gameModeId = Guid.Parse("e921d1e6-416b-c31f-1291-74930c330b7b");
						break;
					case "ggteam":
						gameModeId = Guid.Parse("a4ed6518-4741-6dcb-35bd-f884aecdc859");
						break;
					case "newmap":
						text = "New Map";
						break;
					case "onefa":
						gameModeId = Guid.Parse("96bd3920-4f36-d026-2b28-c683eb0bcac5");
						break;
					case "snowball":
						gameModeId = Guid.Parse("57038d6d-49b1-3a74-c5ef-3395d9f23a97");
						break;
					default:
						text = textInfo.ToTitleCase(queueId);
						break;
					}
					if (text == "")
					{
						Dictionary<Guid, string> dictionary2 = JsonSerializer.Deserialize<Dictionary<Guid, string>>(await File.ReadAllTextAsync(Constants.LocalAppDataPath + "\\ValAPI\\gamemode.txt").ConfigureAwait(continueOnCapturedContext: false));
						if (dictionary2 != null && dictionary2.TryGetValue(gameModeId, out var value2))
						{
							MatchInfo.GameMode = value2;
						}
					}
					else
					{
						MatchInfo.GameMode = text;
					}
					MatchInfo.GameModeImage = new Uri(Constants.LocalAppDataPath + $"\\ValAPI\\gamemodeimg\\{gameModeId}.png");
				}
				break;
			}
			catch (Exception propertyValue)
			{
				Constants.Log.Error("GetPresenceInfoAsync Failed; To Base 64 failed: {Exception}", propertyValue);
			}
		}
		return playerUiData;
	}
}
