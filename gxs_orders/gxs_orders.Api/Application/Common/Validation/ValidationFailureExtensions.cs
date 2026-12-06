using FluentValidation.Results;
using gxs.core.Results;

namespace gxs_orders.Api.Application.Common.Validation;

public static class ValidationFailureExtensions
{
    public static IEnumerable<Error> ToErrors(this IEnumerable<ValidationFailure> failures)
        => failures.Select(f => new Error(f.ErrorMessage, f.PropertyName));
}
