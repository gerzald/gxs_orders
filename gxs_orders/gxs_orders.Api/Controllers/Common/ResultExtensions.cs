using gxs_orders.Api.Application.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace gxs_orders.Api.Controllers.Common;

public static class ResultExtensions
{
    public static ActionResult<T> ToActionResult<T>(this ControllerBase controller, Result<T> result)
    {
        if (result.IsSuccess)
            return controller.Ok(result.Value);

        return ToErrorResult(controller, result);
    }

    public static IActionResult ToActionResult(this ControllerBase controller, Result result)
    {
        if (result.IsSuccess)
            return controller.NoContent();

        return ToErrorResult(controller, result);
    }

    public static ActionResult<T> ToCreatedAtActionResult<T>(
        this ControllerBase controller,
        Result<T> result,
        string actionName,
        Func<T, object> routeValues)
    {
        if (result.IsSuccess)
            return controller.CreatedAtAction(actionName, routeValues(result.Value!), result.Value);

        return ToErrorResult(controller, result);
    }

    private static ObjectResult ToErrorResult(ControllerBase controller, IOperationResult result)
    {
        switch (result.Status)
        {
            case ResultStatus.ValidationError:
                Dictionary<string, string[]> errors = result.Errors
                    .GroupBy(e => e.Field ?? string.Empty)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.Message).ToArray());

                ValidationProblemDetails validation = new(errors)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Uno o más errores de validación."
                };
                return new BadRequestObjectResult(validation);

            case ResultStatus.NotFound:
                return new NotFoundObjectResult(CreateProblem(
                    StatusCodes.Status404NotFound, "Recurso no encontrado.", result));

            default:
                return new UnprocessableEntityObjectResult(CreateProblem(
                    StatusCodes.Status422UnprocessableEntity, "Regla de negocio incumplida.", result));
        }
    }

    private static ProblemDetails CreateProblem(int status, string title, IOperationResult result)
        => new()
        {
            Status = status,
            Title = title,
            Detail = string.Join(" ", result.Errors.Select(e => e.Message))
        };
}
