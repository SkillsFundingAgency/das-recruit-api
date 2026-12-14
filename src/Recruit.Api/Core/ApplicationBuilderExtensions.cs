namespace SFA.DAS.Recruit.Api.Core;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseUnsafeDeveloperToolsMiddleware(this IApplicationBuilder applicationBuilder)
    {
        applicationBuilder.Use(async (context, next) =>
        {
            if (context.Request.Path.StartsWithSegments("/scalar") || context.Request.Path.StartsWithSegments("/graphql"))
            {
                context.Response.Headers.ContentSecurityPolicy = "script-src 'self' 'unsafe-eval' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; ";
            }
            await next();
        });

        return applicationBuilder;
    }
}