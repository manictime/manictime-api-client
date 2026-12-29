# ManicTime API Client

ManicTime API client enables querying ManicTime servers using command line. It supports cloud or on-premises servers. It also serves as a sample app for using [ManicTime Cloud API](https://docs.manictime.com/server/api/cloud-authentication).

On-premises servers have one of two sign-in systems, and the commands below differ between them:

- **New sign-in system**: available from ManicTime Server v2026.3 and the default for new installations. You sign in with the browser, or use an API token.
- **Old sign-in system**: used by older servers. A server updated from an older version keeps it until an administrator switches to the new one. You use a ManicTime username and password, or Windows authentication.

To see which system your server uses, see [Sign-in methods](https://docs.manictime.com/server/administration/sign-in-methods).

## Download

You can [download](https://github.com/manictime/manictime-api-client/releases/latest) the latest version of ManicTime API Client for Windows, macOS and Linux.

## Usage

In the commands below, `<server URL>` is the API address of your server, for example `https://manictime.example.com/api`.

### Display help

    mtapi -?

### Display help for command

    mtapi auth login -?

### Login to to get access token

Cloud (default callback URL http://127.0.0.1:4040)

    mtapi auth login --client-id <client ID> --client-secret <client secret>

Cloud (custom callback URL)

    mtapi auth login --client-id <client ID> --client-secret <client secret> --callback-url <callback URL>

Server with the new sign-in system (native application)

    mtapi auth login --server-url <server URL> --client-id <client ID>

Server with the new sign-in system (web application)

    mtapi auth login --server-url <server URL> --client-id <client ID> --client-secret <client secret>

Server with the old sign-in system and ManicTime users

    mtapi auth login --server-url <server URL> --username <username> --password <password>

Server with the old sign-in system and ManicTime users (interactive password)

    mtapi auth login --server-url <server URL> --username <username>

For the new sign-in system, an administrator registers the application on the Developer page of the server, with the callback URL http://127.0.0.1:4040. See [On premise authentication](https://docs.manictime.com/server/api/on-premise-authentication).

### Refresh access token

Cloud

    mtapi auth refresh --client-id <client ID> --client-secret <client secret> --refresh-token <refresh token>

Server with the new sign-in system (leave out the client secret for a native application)

    mtapi auth refresh --server-url <server URL> --client-id <client ID> --client-secret <client secret> --refresh-token <refresh token>

Each refresh also returns a refresh token. Always use the latest one for the next refresh.

### Use API

Cloud

    mtapi get timelines --access-token <access token> 

Server with the new sign-in system (access token from login, or an API token from the Developer page)

    mtapi get timelines --server-url <server URL> --access-token <access token or API token>

Server with the old sign-in system and ManicTime users
    
    mtapi get timelines --server-url <server URL> --access-token <access token>     

Server with the old sign-in system and Windows users (as current user)

    mtapi get timelines --server-url <server URL>

Server with the old sign-in system and Windows users (as different user)

    mtapi get timelines --server-url <server URL> --username <username> --password <password>

Server with the old sign-in system and Windows users (as different user, interactive password)

    mtapi get timelines --server-url <server URL> --username <username>
