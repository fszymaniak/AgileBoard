namespace AgileBoard.Application.Abstractions;

/// <summary>Marker for a request that reads state without changing it.</summary>
public interface IQuery<TResult>
{
}
