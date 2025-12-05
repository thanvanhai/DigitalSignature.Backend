// API/Controllers/BaseApiController.cs
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DigitalSignature.API.Controllers;

/// <summary>
/// Base controller for all API controllers
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    private ISender? _mediator;

    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    /// <summary>
    /// Return success response
    /// </summary>
    protected IActionResult Success<T>(T data, string? message = null)
    {
        return Ok(new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data
        });
    }

    /// <summary>
    /// Return created response
    /// </summary>
    protected IActionResult Created<T>(T data, string? location = null, string? message = null)
    {
        var response = new ApiResponse<T>
        {
            Success = true,
            Message = message ?? "Resource created successfully",
            Data = data
        };

        if (!string.IsNullOrEmpty(location))
        {
            return CreatedAtAction(location, response);
        }

        return StatusCode(201, response);
    }

    /// <summary>
    /// Return bad request response
    /// </summary>
    protected IActionResult BadRequest(string message, List<string>? errors = null)
    {
        return BadRequest(new ApiResponse<object>
        {
            Success = false,
            Message = message,
            Errors = errors
        });
    }

    /// <summary>
    /// Return not found response
    /// </summary>
    protected IActionResult NotFound(string message)
    {
        return NotFound(new ApiResponse<object>
        {
            Success = false,
            Message = message
        });
    }
}

/// <summary>
/// Standard API response wrapper
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}