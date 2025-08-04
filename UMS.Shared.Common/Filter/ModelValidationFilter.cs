using Microsoft.AspNetCore.Mvc.Filters;

namespace UMS.Shared.Common.Filter
{
    public class ModelValidationFilter : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    item => item.Key,
                    item => item.Value?.Errors.First().ErrorMessage
                );

                var firstError = errors.FirstOrDefault();

                throw new ModelValidationException(firstError.Key, firstError.Value ?? "Invalid value", errors);
            }
        }
    }
}
