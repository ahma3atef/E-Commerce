using Microsoft.AspNetCore.Mvc;
using Revision.API.DTOs;

namespace Revision.API.Extentions
{
    public static class ServiceCollectionExtensions
    {
        // Customizes the automatic [ApiController] validation response
        // to match the { message, statusCode } format used everywhere else
        public static IServiceCollection AddCustomValidationResponse(this IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(e => e.Value.Errors.Count > 0)
                        .SelectMany(e => e.Value.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    var response = new ErrorResponseDto
                    {
                        Message = string.Join(" | ", errors),
                        StatusCode = StatusCodes.Status400BadRequest
                    };

                    return new BadRequestObjectResult(response);
                };
            });

            return services;
        }
    }
}
