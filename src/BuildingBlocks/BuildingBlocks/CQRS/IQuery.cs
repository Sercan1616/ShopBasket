using MediatR;

namespace BuildingBlocks.CQRS;
public interface IQuery<out TResponse> : IRequest<TResponse> where TResponse : notnull // QUERY null olamaz // Bu şekilde sorumlulukları ayırdık.
{
}

