namespace LasawangIPT.Domain.Commands;

public interface ICommandHandler<in TCommand>
{
    Task ExecuteAsync(TCommand command);
}
