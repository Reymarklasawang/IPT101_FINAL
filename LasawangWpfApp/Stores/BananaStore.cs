using LasawangIPT.Domain.Models;
using System.Collections.ObjectModel;

namespace LasawangWpfApp.Stores;

public class BananaStore
{
    private readonly ObservableCollection<Banana> _bananas = new();

    public IEnumerable<Banana> Bananas => _bananas;

    public event Action? BananasChanged;

    public void SetBananas(IEnumerable<Banana> bananas)
    {
        _bananas.Clear();
        foreach (var banana in bananas)
        {
            _bananas.Add(banana);
        }
        BananasChanged?.Invoke();
    }

    public void AddBanana(Banana banana)
    {
        _bananas.Add(banana);
        BananasChanged?.Invoke();
    }

    public void RemoveBanana(Banana banana)
    {
        _bananas.Remove(banana);
        BananasChanged?.Invoke();
    }
}
