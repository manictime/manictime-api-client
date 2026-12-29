using System.CommandLine;
using System.CommandLine.Invocation;
using System.Threading.Tasks;

namespace ManicTime.Api.Client.Commands.Auth.Login
{
    public class LoginCommand : Command
    {
        public LoginCommand() : base("login", "Perform login")
        {
            AddOption(new Option<string>("--client-id", "Client ID [cloud or new sign-in system]"));
            AddOption(new Option<string>("--client-secret", "Client secret [not needed for a native application on a server]"));
            AddOption(new Option<string>("--callback-url",
                $"Callback URL where mtapi will listen for authorization code (default: {Urls.DefaultCallback}) [cloud or new sign-in system]"));
            AddOption(new Option<string>("--server-url", "Server URL [server only]"));
            AddOption(new Option<string>("--username", "Username [old sign-in system with ManicTime users]"));
            AddOption(new Option<string>("--password", "Password [old sign-in system with ManicTime users]"));

            AddValidator(new CommandValidator()
                .AddAnyRequired("--client-id", "--server-url")
                .AddConditionalRequired("!--server-url", "--client-secret")
                .AddConditionalNotAllowed("--client-id", "--username", "--password")
                .AddConditionalNotAllowed("!--client-id", "--client-secret", "--callback-url")
                .Validate);

            Handler = CommandHandler.Create<string, string, string, string, string, string>(HandleAsync);
        }

        private Task HandleAsync(string clientId, string clientSecret, string callbackUrl, string serverUrl, string username, string password)
        {
            if (clientId != null)
                return BrowserLoginHandler.HandleAsync(serverUrl, clientId, clientSecret, callbackUrl);
            return PasswordLoginHandler.HandleAsync(serverUrl, username, password);
        }
    }
}