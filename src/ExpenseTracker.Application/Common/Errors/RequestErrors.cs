namespace ExpenseTracker.Application.Common.Errors;

#region RequestErrors
/// <summary>
/// Request-shape errors shared by every application handler.
/// </summary>
public static class RequestErrors
{
    public static Error Required => Error.Validation(
        code: "request.required",
        description: "The request is required.");
}
#endregion