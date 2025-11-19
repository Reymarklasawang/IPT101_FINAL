using LasawangIPT.Domain.Commands;
using LasawangIPT.Domain.Models;

namespace LasawangIPT.Framework.Commands;

public class CreateBananaCommandHandler : ICommandHandler<CreateBananaCommand>
{
    private readonly BananaDbContext _context;

    public CreateBananaCommandHandler(BananaDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteAsync(CreateBananaCommand command)
    {
        var banana = new Banana
        {
            Variety = command.Variety,
            Color = command.Color,
            Size = command.Size,
            Origin = command.Origin,
            CreatedDate = DateTime.Now
        };

        _context.Bananas.Add(banana);
        await _context.SaveChangesAsync();
    }
}
