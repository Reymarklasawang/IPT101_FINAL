using LasawangIPT.Domain.Commands;

namespace LasawangIPT.Framework.Commands;

public class DeleteBananaCommandHandler : ICommandHandler<DeleteBananaCommand>
{
    private readonly BananaDbContext _context;

    public DeleteBananaCommandHandler(BananaDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteAsync(DeleteBananaCommand command)
    {
        var banana = await _context.Bananas.FindAsync(command.Id);
        if (banana != null)
        {
            _context.Bananas.Remove(banana);
            await _context.SaveChangesAsync();
        }
    }
}
