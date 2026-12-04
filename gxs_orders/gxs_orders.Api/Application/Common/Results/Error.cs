namespace gxs_orders.Api.Application.Common.Results;

public record Error(string Message, string? Field = null);
