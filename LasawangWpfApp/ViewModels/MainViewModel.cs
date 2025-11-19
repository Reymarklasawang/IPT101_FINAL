using LasawangIPT.Domain.Commands;
using LasawangIPT.Domain.Models;
using LasawangIPT.Domain.Queries;
using LasawangIPT.Framework.Commands;
using LasawangIPT.Framework.Queries;
using LasawangWpfApp.Commands;
using LasawangWpfApp.Stores;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace LasawangWpfApp.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly BananaStore _bananaStore;
    private readonly IServiceScopeFactory _scopeFactory;

    private Banana? _selectedBanana;
    private string _variety = string.Empty;
    private string _color = string.Empty;
    private string _size = string.Empty;
    private string _origin = string.Empty;
    private string _statusMessage = "Ready";

    public MainViewModel(
        BananaStore bananaStore,
        IServiceScopeFactory scopeFactory)
    {
        _bananaStore = bananaStore;
        _scopeFactory = scopeFactory;

        CreateCommand = new RelayCommand(async _ => await CreateBanana());
        UpdateCommand = new RelayCommand(async _ => await UpdateBanana(), _ => SelectedBanana != null);
        DeleteCommand = new RelayCommand(async _ => await DeleteBanana(), _ => SelectedBanana != null);
        ClearCommand = new RelayCommand(_ => ClearInputs());

        _bananaStore.BananasChanged += OnBananasChanged;
        LoadBananas();
    }

    public ObservableCollection<Banana> Bananas { get; } = new();

    public Banana? SelectedBanana
    {
        get => _selectedBanana;
        set
        {
            _selectedBanana = value;
            OnPropertyChanged();
            if (value != null)
            {
                Variety = value.Variety;
                Color = value.Color;
                Size = value.Size;
                Origin = value.Origin;
            }
        }
    }

    public string Variety
    {
        get => _variety;
        set { _variety = value; OnPropertyChanged(); }
    }

    public string Color
    {
        get => _color;
        set { _color = value; OnPropertyChanged(); }
    }

    public string Size
    {
        get => _size;
        set { _size = value; OnPropertyChanged(); }
    }

    public string Origin
    {
        get => _origin;
        set { _origin = value; OnPropertyChanged(); }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set { _statusMessage = value; OnPropertyChanged(); }
    }

    public ICommand CreateCommand { get; }
    public ICommand UpdateCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand ClearCommand { get; }

    private async void LoadBananas()
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var queryHandler = scope.ServiceProvider.GetRequiredService<GetAllBananasQueryHandler>();
            var result = await queryHandler.HandleAsync(new GetAllBananasQuery());
            _bananaStore.SetBananas(result.Bananas);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading bananas: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task CreateBanana()
    {
        if (string.IsNullOrWhiteSpace(Variety))
        {
            MessageBox.Show("Please enter a variety!", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var createHandler = scope.ServiceProvider.GetRequiredService<CreateBananaCommandHandler>();
            
            await createHandler.ExecuteAsync(new CreateBananaCommand
            {
                Variety = Variety,
                Color = Color,
                Size = Size,
                Origin = Origin
            });

            ClearInputs();
            LoadBananas();
            StatusMessage = $"Created: {Variety}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error creating banana: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task UpdateBanana()
    {
        if (SelectedBanana == null) return;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var updateHandler = scope.ServiceProvider.GetRequiredService<UpdateBananaCommandHandler>();
            
            await updateHandler.ExecuteAsync(new UpdateBananaCommand
            {
                Id = SelectedBanana.Id,
                Variety = Variety,
                Color = Color,
                Size = Size,
                Origin = Origin
            });

            LoadBananas();
            ClearInputs();
            StatusMessage = $"Updated: {Variety}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error updating banana: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task DeleteBanana()
    {
        if (SelectedBanana == null)
        {
            MessageBox.Show("Please select a banana to delete!", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show($"Delete {SelectedBanana.Variety}?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result != MessageBoxResult.Yes) return;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var deleteHandler = scope.ServiceProvider.GetRequiredService<DeleteBananaCommandHandler>();
            
            await deleteHandler.ExecuteAsync(new DeleteBananaCommand { Id = SelectedBanana.Id });
            
            var deletedVariety = SelectedBanana.Variety;
            LoadBananas();
            ClearInputs();
            StatusMessage = $"Deleted: {deletedVariety}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error deleting banana: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ClearInputs()
    {
        Variety = string.Empty;
        Color = string.Empty;
        Size = string.Empty;
        Origin = string.Empty;
        SelectedBanana = null;
    }

    private void OnBananasChanged()
    {
        Bananas.Clear();
        foreach (var banana in _bananaStore.Bananas)
        {
            Bananas.Add(banana);
        }
    }
}
