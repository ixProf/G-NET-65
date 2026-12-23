using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Application.AppServices.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ECommerce.API.Attributes
{
    public class RedisCacheAttribute :  ActionFilterAttribute
    {
        private readonly int _durationInSeconds;
        public RedisCacheAttribute(int durationInSeconds = 60)
        {
            _durationInSeconds = durationInSeconds;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Get Cache service from Container (DI)
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
            // IF Data Exists in Cache => Take it from Cache and Skip Endpoints
            var cacheKey = GenerateCacheKey(context.HttpContext.Request);
            var cachedData = await cacheService.GetDataAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedData))
            {
                context.Result = new ContentResult
                {
                    Content = cachedData,
                    ContentType = "application/json",
                    StatusCode = 200
                };
                return;
            }
            // IF Data Not Exists in Cache ? => Execute Endpoint + store Result in Cache

            var executedContext = await next.Invoke();
            if (executedContext.Result is OkObjectResult {Value: not null} ok)
            {
                await cacheService.SetDataAsync(cacheKey, ok.Value, TimeSpan.FromSeconds(_durationInSeconds));
            }

        }
        private string GenerateCacheKey(HttpRequest request)
        {
            var key = new StringBuilder();
            key.Append(request.Path);
            if (request.Query.Any())
            {
                key.Append("?");
                foreach(var item in request.Query.OrderBy(x => x.Key))
                {
                    key.Append($"{item.Key}={item.Value}&");
                }
            }
            return key.ToString();
        }
    }
}