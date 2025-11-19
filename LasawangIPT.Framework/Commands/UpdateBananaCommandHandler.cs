using LasawangIPT.Domain.Commands;
using Microsoft.EntityFrameworkCore;

namespace LasawangIPT.Framework.Commands;

public class UpdateBananaCommandHandler : ICommandHandler<UpdateBananaCommand>
{
    private readonly BananaDbContext _context;

    public UpdateBananaCommandHandler(BananaDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteAsync(UpdateBananaCommand command)
    {
        var banana = await _context.Bananas.FindAsync(command.Id);
        if (banana != null)
        {
            banana.Variety = command.Variety;
            banana.Color = command.Color;
            banana.Size = command.Size;
            banana.Origin = command.Origin;
            await _context.SaveChangesAsync();
        }
    }
}
