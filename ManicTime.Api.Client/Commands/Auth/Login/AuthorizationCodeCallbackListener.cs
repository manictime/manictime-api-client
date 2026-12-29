using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace ManicTime.Api.Client.Commands.Auth.Login
{
    public static class AuthorizationCodeCallbackListener
    {
        public static async Task<Task<string>> StartAsync(string redirectUri, string state)
        {
            TaskCompletionSource<string> authorizationCodeTcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            WebApplicationBuilder builder = WebApplication.CreateBuilder();
            builder.Logging.ClearProviders();
            builder.WebHost.UseUrls(redirectUri);
            WebApplication app = builder.Build();
            app.MapGet("/", context =>
            {
                if (context.Request.Query["state"] == state)
                {
                    context.Response.WriteAsync("Login success");
                    string authorizationCode = context.Request.Query["code"];
                    authorizationCodeTcs.SetResult(authorizationCode);
                }
                else
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    context.Response.WriteAsync("Login error");
                    authorizationCodeTcs.SetException(new InvalidOperationException("Authorization code received with invalid state"));
                }
                app.StopAsync().ContinueWith(_ => app.DisposeAsync());
                return Task.CompletedTask;
            });
            // Ctrl+C stops only the web application, so stop waiting for the authorization code too.
            app.Lifetime.ApplicationStopping.Register(() => authorizationCodeTcs.TrySetCanceled());
            await app.StartAsync();
            return authorizationCodeTcs.Task;
        }
    }
}
