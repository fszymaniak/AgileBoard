using AgileBoard.Application.Abstractions;
using AgileBoard.Application.Commands;
using AgileBoard.Application.Commands.Handlers;
using Microsoft.Extensions.DependencyInjection;

namespace AgileBoard.Application;

public static class Extensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICommandHandler<CreateDraftEpic>, CreateDraftEpicHandler>();
        services.AddScoped<ICommandHandler<CreateFinalEpic>, CreateFinalEpicHandler>();
        services.AddScoped<ICommandHandler<UpdateDraftEpic>, UpdateDraftEpicHandler>();
        services.AddScoped<ICommandHandler<UpdateFinalEpic>, UpdateFinalEpicHandler>();
        services.AddScoped<ICommandHandler<DeleteEpic>, DeleteEpicHandler>();

        return services;
    }
}