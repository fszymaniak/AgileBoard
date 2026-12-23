using System.Reflection;
using AgileBoard.Application.Abstractions;
using AgileBoard.Infrastructure.DAL;
using NetArchTest.Rules;
using Xunit;

namespace AgileBoard.Unit.Tests.Architecture;

public class CqrsTests
{
    private static readonly Assembly ApplicationAssembly = typeof(ICommand).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(AgileBoardDbContext).Assembly;

    [Fact]
    public void Every_Command_Should_Have_Exactly_One_Handler()
    {
        var commands = ApplicationAssembly.GetTypes().Where(x => x.IsClass && typeof(ICommand).IsAssignableFrom(x)).ToList();

        Assert.NotEmpty(commands);
        Assert.All(commands, command => Assert.Single(FindImplementations(typeof(ICommandHandler<>).MakeGenericType(command))));
    }

    [Fact]
    public void Every_Query_Should_Have_Exactly_One_Handler()
    {
        var queries = ApplicationAssembly.GetTypes()
            .Where(x => x.IsClass)
            .SelectMany(x => x.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQuery<>))
                .Select(i => typeof(IQueryHandler<,>).MakeGenericType(x, i.GetGenericArguments()[0])))
            .ToList();

        Assert.NotEmpty(queries);
        Assert.All(queries, handler => Assert.Single(FindImplementations(handler)));
    }

    [Fact]
    public void Query_Handlers_Should_Not_Use_Write_Side()
    {
        var handlers = Types.InAssembly(InfrastructureAssembly).That().ImplementInterface(typeof(IQueryHandler<,>));
        Assert.NotEmpty(handlers.GetTypes());

        var result = handlers.ShouldNot()
            .HaveDependencyOnAny("AgileBoard.Core.Repositories", "AgileBoard.Core.DomainServices", "AgileBoard.Application.Commands")
            .GetResult();

        Assert.True(result.IsSuccessful, $"Query handlers should not use the write side. Violations: {string.Join(", ", result.FailingTypeNames ?? new List<string>())}");
    }

    [Fact]
    public void Command_Handlers_Should_Not_Use_Read_Side()
    {
        var handlers = Types.InAssembly(ApplicationAssembly).That().ImplementInterface(typeof(ICommandHandler<>));
        Assert.NotEmpty(handlers.GetTypes());

        var result = handlers.ShouldNot()
            .HaveDependencyOnAny("AgileBoard.Application.DTO", "AgileBoard.Application.Queries")
            .GetResult();

        Assert.True(result.IsSuccessful, $"Command handlers should not use the read side. Violations: {string.Join(", ", result.FailingTypeNames ?? new List<string>())}");
    }

    private static IEnumerable<Type> FindImplementations(Type handlerInterface) =>
        new[] { ApplicationAssembly, InfrastructureAssembly }
            .SelectMany(x => x.GetTypes())
            .Where(x => x.IsClass && handlerInterface.IsAssignableFrom(x));
}
