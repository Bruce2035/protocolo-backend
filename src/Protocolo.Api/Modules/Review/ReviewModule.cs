using Protocolo.Api.Modules.Review.Application;
using Protocolo.Api.Modules.Review.Endpoints;

namespace Protocolo.Api.Modules.Review;

public static class ReviewModule
{
    public static IServiceCollection AddReviewModule(this IServiceCollection services) =>
        services.AddReviewApplication();

    public static IEndpointRouteBuilder MapReviewModule(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("/api/review")
            .WithTags("Review")
            .RequireAuthorization()
            .MapReviewEndpoints();

        return endpoints;
    }
}
