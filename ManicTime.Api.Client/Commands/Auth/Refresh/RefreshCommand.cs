using System;
using System.Collections.Generic;
using System.CommandLine;
using System.CommandLine.Invocation;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ManicTime.Api.Client.Commands.Auth.Refresh
{
    public class RefreshCommand : Command
    {
        public RefreshCommand() : base("refresh", "Refresh tokens [cloud or new sign-in system]")
        {
            AddOption(new Option<string>("--client-id", "Client ID"));
            AddOption(new Option<string>("--client-secret", "Client secret [not needed for a native application on a server]"));
            AddOption(new Option<string>("--refresh-token", "Refresh token"));
            AddOption(new Option<string>("--server-url", "Server URL [server only]"));

            AddValidator(new CommandValidator()
                .AddAllRequired("--client-id", "--refresh-token")
                .AddConditionalRequired("!--server-url", "--client-secret")
                .Validate);

            Handler = CommandHandler.Create<string, string, string, string>(HandleAsync);
        }

        private static async Task HandleAsync(string clientId, string clientSecret, string refreshToken, string serverUrl)
        {
            using HttpClient client = HttpClientFactory.Create();

            JsonElement configuration = await client.GetAsJsonAsync(Urls.OpenIdConnectConfiguration(serverUrl));

            Dictionary<string, string> tokenParameters = new()
            {
                ["grant_type"] = "refresh_token",
                ["refresh_token"] = refreshToken,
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
