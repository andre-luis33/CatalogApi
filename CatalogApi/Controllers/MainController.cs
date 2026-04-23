using System.Net;
using CatalogApi.Common.Dtos.Response;
using Microsoft.AspNetCore.Mvc;

namespace CatalogApi.Controllers;

public class MainController : ControllerBase
{
	[NonAction]
	protected IActionResult ErrorResponse(HttpStatusCode status, string? message = null)
	{
		int statusInt = (int)status;
		if (statusInt < 400)
			throw new ArgumentException("Error response should only have status 4xx or 5xx");

		if (status == HttpStatusCode.InternalServerError && string.IsNullOrEmpty(message))
			message = "Internal Server Error, please try again later or contact support.";
		else if (string.IsNullOrEmpty(message))
			message = "Error attempting to do current operation, please try again later or contact support.";

		return StatusCode((int)status, new DefaultErrorResponseDto { Message = message });
	}
}
