using LasawangIPT.Domain.Queries;
using Microsoft.EntityFrameworkCore;

namespace LasawangIPT.Framework.Queries;

public class GetAllBananasQueryHandler : IQueryHandler<GetAllBananasQuery, GetAllBananasQueryResult>
{
    private readonly BananaDbContext _context;

    public GetAllBananasQueryHandler(BananaDbContext context)
    {
        _context = context;
    }

    public async Task<GetAllBananasQueryResult> HandleAsync(GetAllBananasQuery query)
    {
        var bananas = await _context.Bananas.ToListAsync();
        return new GetAllBananasQueryResult { Bananas = bananas };
    }
}
