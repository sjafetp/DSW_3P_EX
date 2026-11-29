using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using DSW_3P_EX.Services;
namespace DSW_3P_EX.Filters;

public class ApiExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        int status = context.Exception switch
        {
            ArgumentException => 400,
            ConflictoException => 409,
            UnauthorizedAccessException => 401,
            _ => 500
        };
        if (status == 500) return;
        context.Result = new ObjectResult(new { detail = context.Exception.Message }) { StatusCode = status };
        context.ExceptionHandled = true;
    }
}