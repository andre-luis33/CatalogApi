using CatalogApi.Common.Dtos.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CatalogApi.Configuration.Filters;

public class ApiExceptionFilter(ILogger<ApiExceptionFilter> logger) : IExceptionFilter
{
	private readonly ILogger<ApiExceptionFilter> _logger = logger;

	public void OnException(ExceptionContext context)
	{
		_logger.LogError(context.Exception, "Untreaded exception occurred, internal server error returned");

		context.Result = new ObjectResult(new DefaultErrorResponseDto { Message = "Internal Server Error, please try again later or contact support." })
		{
			StatusCode = StatusCodes.Status500InternalServerError,
		};
	}
}
