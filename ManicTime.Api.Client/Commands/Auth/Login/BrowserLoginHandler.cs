using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.WebUtilities;

namespace ManicTime.Api.Client.Commands.Auth.Login
{
    /// <summary>
    /// Login in the browser, for ManicTime Cloud and for servers with the new sign-in system.
    /// </summary>
    public static class BrowserLoginHandler
    {
        private const string CloudScope = "openid profile api:read api:write offline_access";

        // Server 2026.3 does not have the api:read and api:write scopes.
        private const string ServerScope = "openid profile manictime.api offline_access";

        /// <param name="serverUrl">Null for ManicTime Cloud.</param>
        /// <param name="clientSecret">Null for a native application on a server, which has no secret.</param>
        public static async Task HandleAsync(string serverUrl, string clientId, string clientSecret, string callbackUrl)
        {
            string nonce = RandomValues.CreateNonce();
            string state = RandomValues.CreateState();
            string codeVerifier = RandomValues.CreateCodeVerifier();
            string codeChallenge = Base64UrlTextEncoder.Encode(SHA256.HashData(Encoding.UTF8.GetBytes(codeVerifier)));
            callbackUrl ??= Urls.DefaultCallback;

            using HttpClient client = HttpClientFactory.Create();

            JsonElement configuration = await client.GetAsJsonAsync(Urls.OpenIdConnectConfiguration(serverUrl));

            Task<string> waitForAuthorizationCodeTask = await AuthorizationCodeCallbackListener.StartAsync(callbackUrl, state);

            string scope = serverUrl == null ? CloudScope : ServerScope;
            Browser.OpenLoginPage(configuration.AuthorizationEndpoint(), nonce, state, codeChallenge, clientId, scope, callbackUrl);

            string authorizationCode = await waitForAuthorizationCodeTask;

            Dictionary<string, string> tokenParameters = new()
            {
                ["grant_type"] = "authorization_code",
                ["code"] = authorizationCode,
                ["redirect_uri"] = callbackUrl,
                ["code_verifier"] = codeVerifier,
                ["client_id"] = clientId
            };
            if (clientSecret != null)
                tokenParameters["client_secret"] = clientSecret;
            JsonElement tokens = await client.PostAndReadAsJsonAsync(
                configuration.TokenEndpoint(),
                new FormUrlEncodedContent(tokenParameters));

            Console.WriteLine(tokens.FormatForDisplay());
        }
    }
}
