using CatalogApi.Common.Dtos.Response;
using Microsoft.AspNetCore.Diagnostics;

namespace CatalogApi.Configuration.Extensions;

public static class ApplicationBuilderExtensions
{

	public static void UseGlobalExceptionHandler(this IApplicationBuilder app, bool showStackTrace = false)
	{
		app.UseExceptionHandler(errorApp =>
		{
			errorApp.Run(async context =>
			{
				context.Response.StatusCode = StatusCodes.Status500InternalServerError;
				context.Response.ContentType = "application/json";

				var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
				if (exceptionHandlerPathFeature?.Error != null)
				{
					var errorResponse = new DefaultErrorResponseDto
					{
						Message = "Internal Server Error, please try again later or contact support.",
					};

					if (showStackTrace)
						errorResponse.StackTrace = exceptionHandlerPathFeature.Error.StackTrace;

					await context.Response.WriteAsJsonAsync(errorResponse);
				}
			});
		});
	}
}
