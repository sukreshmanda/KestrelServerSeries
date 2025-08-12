using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http.Features;

namespace SampleWebAPI;

public class SimpleHttpApplication : IHttpApplication<HttpContext>
{
    public HttpContext CreateContext(IFeatureCollection contextFeatures)
    {
        return new DefaultHttpContext(contextFeatures);
    }

    public Task ProcessRequestAsync(HttpContext context)
    {
        context.Response.StatusCode = 200;
        context.Response.ContentType = "text/plain";
        return context.Response.WriteAsync("Hello from raw Kestrel!!!!");
    }

    public void DisposeContext(HttpContext context, Exception? exception)
    {
    }
}
