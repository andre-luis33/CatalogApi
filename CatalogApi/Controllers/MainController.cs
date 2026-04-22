using System.Net;
using CatalogApi.Common.Dtos.Response;
using Microsoft.AspNetCore.Mvc;

namespace CatalogApi.Controllers;

public class MainController : ControllerBase
{
	[NonAction]
	public IActionResult ErrorResponse(HttpStatusCode status, string message)
	{
		int statusInt = (int)status;
		if (statusInt < 400)
			throw new ArgumentException("Error response should only have status 4xx or 5xx");

		return StatusCode((int)status, new DefaultErrorResponseDto { Message = message });
	}
}
