using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.Server.Kestrel.Transport.Sockets;
using Microsoft.Extensions.Options;
using SampleWebAPI;

const int port = 8080;
var loggerFactory = new LoggerFactory();

var serverOptions = GetKestrelServerOptions();
var transportFactory = GetSocketTransportFactory(loggerFactory);

var server = new KestrelServer(serverOptions, transportFactory, loggerFactory);

await server.StartAsync(new SimpleHttpApplication(), CancellationToken.None);

Console.WriteLine($@"Kestrel running on http://localhost:{port}");
Console.WriteLine("Press ENTER to stop...");
Console.ReadLine();
await server.StopAsync(CancellationToken.None);




return;


IOptions<KestrelServerOptions> GetKestrelServerOptions()
{
    var kestrelServerOptions = new KestrelServerOptions();
    
    kestrelServerOptions.ListenAnyIP(port); // Port to listen to
    kestrelServerOptions.Limits.MaxRequestBodySize = int.MaxValue; // Limit Request Size
    kestrelServerOptions.Limits.MaxConcurrentConnections = 20; // Limit concurrent connections
    
    var optionsWrapper = new OptionsWrapper<KestrelServerOptions>(kestrelServerOptions);
    return optionsWrapper;
}

IConnectionListenerFactory GetSocketTransportFactory(LoggerFactory loggerFactory1)
{
    var transportOptions = new OptionsWrapper<SocketTransportOptions>(new SocketTransportOptions());

    var socketTransportFactory = new SocketTransportFactory(transportOptions, loggerFactory1);
    return socketTransportFactory;
}