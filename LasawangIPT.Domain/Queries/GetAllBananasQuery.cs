using LasawangIPT.Domain.Models;

namespace LasawangIPT.Domain.Queries;

public class GetAllBananasQuery
{
}

public class GetAllBananasQueryResult
{
    public List<Banana> Bananas { get; set; } = new();
}
