using FoodOptimizer.Application.Dtos;
using FoodOptimizer.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOptimizer.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/optimize")]
public sealed class OptimizeController(IOptimizationService optimization) : ControllerBase
{
    /// <summary>
    /// Returns every combination of dishes that feeds the most people, least waste first.
    /// </summary>
    /// <remarks>
    /// Send <c>{}</c> to use the stock in the database, or pass <c>inventory</c> to try
    /// "what if" quantities without saving them.
    /// </remarks>
    [HttpPost]
    [ProducesResponseType<OptimizeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<OptimizeResponse> Optimize(OptimizeRequest request, CancellationToken cancellationToken) =>
        await optimization.OptimizeAsync(request, cancellationToken);
}
