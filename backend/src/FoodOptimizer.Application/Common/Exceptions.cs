namespace FoodOptimizer.Application.Common;

/// <summary>The request was understood but its values are not acceptable (maps to HTTP 400).</summary>
public sealed class RequestValidationException(string message) : Exception(message);

/// <summary>The request clashes with existing data, e.g. a taken username (maps to HTTP 409).</summary>
public sealed class ConflictException(string message) : Exception(message);
