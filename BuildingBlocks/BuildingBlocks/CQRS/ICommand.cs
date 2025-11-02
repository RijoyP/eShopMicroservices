using MediatR;

namespace BuildingBlocks.CQRS
{
    public interface ICommand: ICommand<Unit>
    {
        void Execute(Unit unit);
    }
    public interface ICommand<out TResponse>: IRequest<TResponse>
    {
    }
}
