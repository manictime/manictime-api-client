using System.CommandLine;

namespace ManicTime.Api.Client.Commands
{
    public static class ApiCommandExtensions
    {
        public static void AddApiAuthOptions(this Command command)
        {
            command.AddOption(new Option<string>("--server-url", "Server URL [server only]"));
            command.AddOption(new Option<string>("--access-token", "Access token or API token [not needed for old sign-in system with Windows users]"));
            command.AddOption(new Option<string>("--username", "Username [old sign-in system with Windows users]"));
            command.AddOption(new Option<string>("--password", "Password [old sign-in system with Windows users]"));
        }
    }
}