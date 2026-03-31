namespace webfilm.Infrastructure.Helpers;

public record AjaxResponse(bool Success, string Message, object? Data = null, object? Errors = null)
{
    public static AjaxResponse Ok(string message, object? data = null)
    {
        return new AjaxResponse(true, message, data);
    }

    public static AjaxResponse Fail(string message, object? errors = null, object? data = null)
    {
        return new AjaxResponse(false, message, data, errors);
    }
}
