using Microsoft.AspNetCore.Mvc.Filters;

namespace CatalogApi.Configuration.Filters;

public class IncomingRequestsLoggingFilter(ILogger<IncomingRequestsLoggingFilter> logger) : IActionFilter
{
	private readonly ILogger<IncomingRequestsLoggingFilter> _logger = logger;

	public void OnActionExecuting(ActionExecutingContext context)
	{
		var method = context.HttpContext.Request.Method;
		var endpoint = context.HttpContext.Request.Path;
		var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

		_logger.LogInformation($"[{now}] {method} {endpoint} #### START ##### ");
	}

	public void OnActionExecuted(ActionExecutedContext context)
	{
		var method = context.HttpContext.Request.Method;
		var endpoint = context.HttpContext.Request.Path;
		var statusCode = context.HttpContext.Response.StatusCode;
		var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

		_logger.LogInformation($"[{now}] {method} {endpoint} #### ENDED WITH STATUS {statusCode} #####");
	}

}
