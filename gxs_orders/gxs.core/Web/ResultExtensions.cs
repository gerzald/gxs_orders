using gxs.core.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace gxs.core.Web;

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

    public static ActionResult<T> ToCreatedResult<T>(this ControllerBase controller, Result<T> result)
    {
        if (result.IsSuccess)
            return controller.StatusCode(StatusCodes.Status201Created, result.Value);

        return ToErrorResult(controller, result);
    }

    public static ActionResult<T> ToAcceptedResult<T>(this ControllerBase controller, Result<T> result, string location)
    {
        if (result.IsSuccess)
            return controller.Accepted(location, result.Value);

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

            case ResultStatus.Conflict:
                return new ConflictObjectResult(CreateProblem(
                    StatusCodes.Status409Conflict, "Petición en conflicto.", result));

            case ResultStatus.ExternalError:
                return new ObjectResult(CreateProblem(
                    StatusCodes.Status502BadGateway, "Error en la plataforma de tareas.", result))
                {
                    StatusCode = StatusCodes.Status502BadGateway
                };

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
