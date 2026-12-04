using E_Commerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace E_Commerce.API.Attriputes
{
    public class RedisCacheAttripute : ActionFilterAttribute 
    {
        private readonly int durationSeconds;

        public RedisCacheAttripute(int durationSeconds = 300)
        {
            this.durationSeconds = durationSeconds;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {

            var CasheService = context.HttpContext.RequestServices.GetRequiredService<ICasheService>();
            var cacheKey = GenerateCacheKeyFromRequest(context.HttpContext.Request);

            var data =await CasheService.GetCacheAsync(cacheKey);

            if(!string.IsNullOrEmpty(data))
            {
                context.Result = new ContentResult
                {
                    Content = data,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }

           var executedContext = await next.Invoke();
            if (executedContext.Result is OkObjectResult{ Value:not null} okObjectResult)
            {
                await CasheService.SetCacheAsync(cacheKey, okObjectResult.Value, TimeSpan.FromMinutes(durationSeconds));
            }
        }

        public static string GenerateCacheKeyFromRequest(HttpRequest request)
        {
            var keyBuilder = new StringBuilder();
            keyBuilder.Append($"{request.Path}");
            if (request.Query.Any())
            {
                keyBuilder.Append("?");
                foreach (var (key,value) in request.Query.OrderBy(x => x.Key))
                {
                keyBuilder.Append(key).Append("=").Append(value).Append("&");
                }
            }
           
            return keyBuilder.ToString();
        }
    }
}
