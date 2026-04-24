using CarolErpPublicWebApp.Contracts;
using CarolErpPublicWebApp.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Net;

namespace CarolErpPublicWebApp.Extensions
{
    public class JwtMiddlewareExtensions
    {
        private readonly RequestDelegate _next;
        private readonly IjwtUtils _ijwtUtils;

        public JwtMiddlewareExtensions(RequestDelegate next, IjwtUtils  ijwtUtils)
        {
            _next = next;
            _ijwtUtils = ijwtUtils;
           
        }

        public async Task Invoke(HttpContext context)
        {
            var endpoint = context.GetEndpoint();
            if (endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() is object)
            {
                await _next(context);
                return;
            }

            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var userId = _ijwtUtils.ValidateToken(token);

            if (userId != null)
            {
                // attach userId to context on successful jwt validation
                context.Items["User"] = userId;
                await _next(context);
            }
            else
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await context.Response.WriteAsync(new ErrorDetails()
                {
                    statusCode = context.Response.StatusCode,
                    message = "Unauthorized"
                }.ToString());
            }
        }
    }
}
