using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TrainingCatalog.Client;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var hostUri = new Uri(builder.HostEnvironment.BaseAddress);
var configuredApiUri = new Uri(builder.Configuration["ApiBaseUrl"] ?? builder.HostEnvironment.BaseAddress);
var clientPort = builder.Configuration["ClientPort"];
var apiPort = builder.Configuration["ApiPort"];

if (!hostUri.IsLoopback && configuredApiUri.IsLoopback &&
	!string.IsNullOrEmpty(clientPort) && !string.IsNullOrEmpty(apiPort))
{
	var forwardedClientPort = $"-{clientPort}.";

	if (hostUri.Host.Contains(forwardedClientPort, StringComparison.OrdinalIgnoreCase))
	{
		var apiHost = hostUri.Host.Replace(forwardedClientPort, $"-{apiPort}.", StringComparison.OrdinalIgnoreCase);
		configuredApiUri = new UriBuilder(hostUri) { Host = apiHost, Port = -1, Path = "/" }.Uri;
	}
}

builder.Services.AddScoped(_ => new HttpClient { BaseAddress = configuredApiUri });

await builder.Build().RunAsync();
