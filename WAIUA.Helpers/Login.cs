using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using RestSharp;
using WAIUA.Objects;

namespace WAIUA.Helpers;

public static class Login
{
	public static async Task<bool> LocalLoginAsync()
	{
		await GetLatestVersionAsync().ConfigureAwait(continueOnCapturedContext: false);
		RestClient client = new RestClient(new RestClientOptions("https://127.0.0.1:" + Constants.Port + "/entitlements/v1/token")
		{
			RemoteCertificateValidationCallback = (object sender, X509Certificate? certificate, X509Chain? chain, SslPolicyErrors sslPolicyErrors) => true
		});
		RestRequest request = new RestRequest().AddHeader("Authorization", "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("riot:" + Constants.LPassword)));
		RestResponse<EntitlementsResponse> restResponse = await client.ExecuteGetAsync<EntitlementsResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		if (!restResponse.IsSuccessful)
		{
			Constants.Log.Error("LocalLoginAsync Failed");
			return false;
		}
		Constants.AccessToken = restResponse.Data.AccessToken;
		Constants.EntitlementToken = restResponse.Data.Token;
		Constants.Ppuuid = restResponse.Data.Subject;
		Constants.Log.Information("Logged in as {Ppuuid}", Constants.Ppuuid);
		return true;
	}

	public static async Task LocalRegionAsync()
	{
		RestClient client = new RestClient(new RestClientOptions(new Uri("https://127.0.0.1:" + Constants.Port + "/product-session/v1/external-sessions"))
		{
			RemoteCertificateValidationCallback = (object sender, X509Certificate? certificate, X509Chain? chain, SslPolicyErrors sslPolicyErrors) => true
		});
		RestRequest request = new RestRequest().AddHeader("Authorization", "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("riot:" + Constants.LPassword))).AddHeader("X-Riot-ClientPlatform", "ew0KCSJwbGF0Zm9ybVR5cGUiOiAiUEMiLA0KCSJwbGF0Zm9ybU9TIjogIldpbmRvd3MiLA0KCSJwbGF0Zm9ybU9TVmVyc2lvbiI6ICIxMC4wLjE5MDQyLjEuMjU2LjY0Yml0IiwNCgkicGxhdGZvcm1DaGlwc2V0IjogIlVua25vd24iDQp9").AddHeader("X-Riot-ClientVersion", Constants.Version);
		RestResponse<ExternalSessionsResponse> restResponse = await client.ExecuteGetAsync<ExternalSessionsResponse>(request).ConfigureAwait(continueOnCapturedContext: false);
		if (!restResponse.IsSuccessful || restResponse.Content == "{}")
		{
			Constants.Log.Error("LocalRegionAsync Failed: {e}", restResponse.ErrorException);
			return;
		}
		using IEnumerator<string[]> enumerator = (from game in restResponse.Data.ExtensionData.Select(delegate(KeyValuePair<string, JsonElement> session)
			{
				KeyValuePair<string, JsonElement> keyValuePair = session;
				return keyValuePair.Value.Deserialize<ExternalSessions>();
			})
			where game != null && game.ProductId == "valorant"
			select game.LaunchConfiguration.Arguments[4].Split('=', '&')).GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return;
		}
		string[] current = enumerator.Current;
		string text = current[1];
		if (!(text == "latam"))
		{
			if (text == "br")
			{
				Constants.Region = "na";
				Constants.Shard = "br";
			}
			else
			{
				Constants.Region = current[1];
				Constants.Shard = current[1];
			}
		}
		else
		{
			Constants.Region = "na";
			Constants.Shard = "latam";
		}
	}

	public static async Task<string> GetNameServiceGetUsernameAsync(Guid puuid)
	{
		if (puuid == Guid.Empty)
		{
			return null;
		}
		RestClient client = new RestClient(new RestClientOptions(new Uri("https://pd." + Constants.Region + ".a.pvp.net/name-service/v2/players"))
		{
			RemoteCertificateValidationCallback = (object sender, X509Certificate? certificate, X509Chain? chain, SslPolicyErrors sslPolicyErrors) => true
		});
		RestRequest request = new RestRequest
		{
			RequestFormat = DataFormat.Json
		};
		AddRiotHeaders(request);
		string[] obj = new string[1] { puuid.ToString() };
		request.AddJsonBody(obj);
		RestResponse restResponse = await client.ExecutePutAsync(request).ConfigureAwait(continueOnCapturedContext: false);
		if (restResponse.IsSuccessful)
		{
			try
			{
				NameServiceResponse[] array = JsonSerializer.Deserialize<NameServiceResponse[]>(restResponse.Content);
				if (array != null && array.Length > 0)
				{
					return array[0].GameName + "#" + array[0].TagLine;
				}
			}
			catch (Exception propertyValue)
			{
				Constants.Log.Error("GetNameServiceGetUsernameAsync Failed: {e}", propertyValue);
				return "";
			}
		}
		Constants.Log.Error("GetNameServiceGetUsernameAsync Failed: {e}", restResponse.ErrorException);
		return "";
	}

	public static RestRequest AddRiotHeaders(RestRequest request)
	{
		request.AddHeader("X-Riot-Entitlements-JWT", Constants.EntitlementToken);
		request.AddHeader("Authorization", "Bearer " + Constants.AccessToken);
		request.AddHeader("X-Riot-ClientPlatform", "ew0KCSJwbGF0Zm9ybVR5cGUiOiAiUEMiLA0KCSJwbGF0Zm9ybU9TIjogIldpbmRvd3MiLA0KCSJwbGF0Zm9ybU9TVmVyc2lvbiI6ICIxMC4wLjE5MDQyLjEuMjU2LjY0Yml0IiwNCgkicGxhdGZvcm1DaGlwc2V0IjogIlVua25vd24iDQp9");
		request.AddHeader("X-Riot-ClientVersion", Constants.Version);
		return request;
	}

	private static async Task GetLatestVersionAsync()
	{
		string path = Constants.LocalAppDataPath + "\\ValAPI\\version.txt";
		if (File.Exists(path))
		{
			string[] array = await File.ReadAllLinesAsync(path).ConfigureAwait(continueOnCapturedContext: false);
			if (array.Length != 0 && !string.IsNullOrWhiteSpace(array[0]))
			{
				Constants.Version = array[0];
				return;
			}
		}
		if (string.IsNullOrWhiteSpace(Constants.Version))
		{
			RestResponse<VapiVersionResponse> restResponse = await new RestClient("https://valorant-api.com/v1").ExecuteGetAsync<VapiVersionResponse>(new RestRequest("/version")).ConfigureAwait(continueOnCapturedContext: false);
			if (restResponse.IsSuccessful && !string.IsNullOrWhiteSpace(restResponse.Data?.Data?.RiotClientVersion))
			{
				Constants.Version = restResponse.Data.Data.RiotClientVersion;
			}
		}
	}

	public static async Task<RestResponse> DoCachedRequestAsync(Method method, string url, bool addRiotAuth, bool bypassCache = false)
	{
		bool attemptCache = method == Method.Get && !bypassCache;
		if (attemptCache && Constants.UrlToBody.TryGetValue(url, out var value))
		{
			return value;
		}
		RestClient client = new RestClient(url);
		RestRequest request = new RestRequest();
		if (addRiotAuth)
		{
			AddRiotHeaders(request);
		}
		RestResponse restResponse = await client.ExecuteAsync(request, method).ConfigureAwait(continueOnCapturedContext: false);
		if (!restResponse.IsSuccessful)
		{
			Constants.Log.Error("Request to {url} Failed: {e}", url, restResponse.ErrorException);
			return restResponse;
		}
		if (attemptCache)
		{
			Constants.UrlToBody.TryAdd(url, restResponse);
		}
		return restResponse;
	}
}
