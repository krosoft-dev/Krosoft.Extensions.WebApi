using Krosoft.Extensions.WebApi.Extensions;
using Krosoft.Extensions.WebApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Krosoft.Extensions.WebApi.Middlewares;

public class CustomExceptionHandlerMiddleware
{
    private readonly ILogger<CustomExceptionHandlerMiddleware> _logProvider;
    private readonly RequestDelegate _next;
    private readonly IOptions<WebApiSettings> _webApiSettings;

    public CustomExceptionHandlerMiddleware(RequestDelegate next,
                                            ILogger<CustomExceptionHandlerMiddleware> logProvider,
                                            IOptions<WebApiSettings> webApiSettings)
    {
        _next = next;
        _logProvider = logProvider;
        _webApiSettings = webApiSettings;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logProvider.LogError(ex, ex.Message);
            await context.HandleExceptionAsync(ex, _webApiSettings.Value.IncludeInnerExceptionDetails);
        }
    }
}
