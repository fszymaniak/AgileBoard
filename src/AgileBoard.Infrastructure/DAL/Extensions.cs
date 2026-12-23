using AgileBoard.Application.Abstractions;
using AgileBoard.Application.DTO;
using AgileBoard.Application.Queries;
using AgileBoard.Core.Repositories;
using AgileBoard.Infrastructure.DAL.Handlers;
using AgileBoard.Infrastructure.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AgileBoard.Infrastructure.DAL;

internal static class Extensions
{
    private const string SectionName = "Postgres";
    
    public static IServiceCollection AddPostgres(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(SectionName);
        services.Configure<PostgresOptions>(section);
        var options = configuration.GetOptions<PostgresOptions>(SectionName);
        
        services.AddDbContext<AgileBoardDbContext>(x => x.UseNpgsql(options.ConnectionString));
        services.AddScoped<IEpicRepository, PostgresEpicRepository>();
        services.AddScoped<IQueryHandler<GetEpic, EpicDto>, GetEpicHandler>();
        services.AddScoped<IQueryHandler<GetEpics, IEnumerable<EpicDto>>, GetEpicsHandler>();
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        return services;
    }

    public static T GetOptions<T>(this IConfiguration configuration, string sectionName) where T : class, new()
    {
        var options = new T();
        var section = configuration.GetSection(sectionName);
        section.Bind(options);

        return options;
    }
}