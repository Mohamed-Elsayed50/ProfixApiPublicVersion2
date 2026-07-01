using Microsoft.AspNetCore.Mvc.ModelBinding;
using ProfixApi.Dtos.Shared;
using ProfixApi.Enums;

namespace ProfixApi.Helpers;

public static class ResponseHelper
{
    public static IActionResult Success<T>(ControllerBase controller, T data, string message = "Success")
    {
        var response = new ResponseDto<T>
        {
            Status = ResponseStatusEnum.Success,
            Data = data,
            Message = message
        };

        return controller.Ok(response);
    }


    public static IActionResult FromModelState(ControllerBase controller, ModelStateDictionary modelState)
    {
        var errors = modelState
            .Where(e => e.Value.Errors.Any())
            .Select(e => new
            {
                Field = e.Key,
                Errors = e.Value.Errors.Select(x => x.ErrorMessage).ToList()
            })
            .ToList();

        var response = new ResponseDto<object>
        {
            Status = ResponseStatusEnum.validationError,
            Data = errors,
            Message = "Validation errors occurred."
        };

        return controller.UnprocessableEntity(response);
    }

    public static IActionResult Fail(ControllerBase controller, string message, ResponseStatusEnum status = ResponseStatusEnum.Failure)
    {
        var response = new ResponseDto<object>
        {
            Status = status,
            Data = null,
            Message = message
        };

        return controller.StatusCode((int)status, response);
    }
}
