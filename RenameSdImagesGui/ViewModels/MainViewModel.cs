using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Ookii.Dialogs.Wpf;
using RenameSdImagesGui.Models;
using RenameSdImagesGui.Services;

namespace RenameSdImagesGui.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly RenameService _renameService = new();
    private readonly SettingsService _settingsService = new();
    private readonly AppSettings _appSettings;
    private bool _isInitializing = true;
    private CancellationTokenSource? _cts;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    private string _folderPath = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    [NotifyCanExecuteChangedFor(nameof(CancelCommand))]
    private bool _isRunning;

    [ObservableProperty]
    private string _statusText = "Select a folder and click Start.";

    [ObservableProperty]
    private SortOrder _selectedSortOrder = SortOrder.Random;

    [ObservableProperty]
    private bool _dupeCheck;

    public bool SortRandom
    {
        get => SelectedSortOrder == SortOrder.Random;
        set { if (value) SelectedSortOrder = SortOrder.Random; }
    }

    public bool SortCreationDate
    {
        get => SelectedSortOrder == SortOrder.CreationDate;
        set { if (value) SelectedSortOrder = SortOrder.CreationDate; }
    }

    public ObservableCollection<string> FolderHistory { get; } = [];
    public ObservableCollection<string> LogEntries { get; } = [];

    public MainViewModel()
    {
        _appSettings = _settingsService.Load();

        foreach (var f in _appSettings.FolderHistory)
            FolderHistory.Add(f);

        SelectedSortOrder = _appSettings.LastSortOrder;
        DupeCheck = _appSettings.LastDupeCheck;
        FolderPath = _appSettings.LastFolder;

        _isInitializing = false;
    }

    partial void OnFolderPathChanged(string value)
    {
        if (_isInitializing || string.IsNullOrEmpty(value)) return;
        PushFolderToHistory(value);
        _settingsService.Save(_appSettings);
    }

    partial void OnSelectedSortOrderChanged(SortOrder value)
    {
        OnPropertyChanged(nameof(SortRandom));
        OnPropertyChanged(nameof(SortCreationDate));
        if (_isInitializing) return;
        _appSettings.LastSortOrder = value;
        _settingsService.Save(_appSettings);
    }

    partial void OnDupeCheckChanged(bool value)
    {
        if (_isInitializing) return;
        _appSettings.LastDupeCheck = value;
        _settingsService.Save(_appSettings);
    }

    [RelayCommand]
    private void Browse()
    {
        var dialog = new VistaFolderBrowserDialog
        {
            Description = "Select folder containing SD images",
            UseDescriptionForTitle = true,
            SelectedPath = Directory.Exists(FolderPath) ? FolderPath : string.Empty
        };
        if (dialog.ShowDialog() == true)
            FolderPath = dialog.SelectedPath;
    }

    [RelayCommand(CanExecute = nameof(CanStart))]
    private async Task StartAsync()
    {
        IsRunning = true;
        LogEntries.Clear();
        StatusText = "Running…";

        using var cts = new CancellationTokenSource();
        _cts = cts;

        var progress = new Progress<string>(msg => LogEntries.Add(msg));

        try
        {
            var result = await Task.Run(() =>
                _renameService.RenameFiles(FolderPath, SelectedSortOrder, DupeCheck, progress, cts.Token));

            StatusText = $"Done — {result.FilesRenamed} renamed, {result.FilesSkipped} skipped.";
            LogEntries.Add($"──────  {result.FilesRenamed} renamed, {result.FilesSkipped} skipped  ──────");
        }
        catch (OperationCanceledException)
        {
            StatusText = "Cancelled.";
            LogEntries.Add("──────  Cancelled  ──────");
        }
        catch (Exception ex)
        {
            StatusText = $"Error: {ex.Message}";
            LogEntries.Add($"Error: {ex.Message}");
        }
        finally
        {
            _cts = null;
            IsRunning = false;
        }
    }

    private bool CanStart() => !string.IsNullOrWhiteSpace(FolderPath) &&
                               Directory.Exists(FolderPath) &&
                               !IsRunning;

    [RelayCommand(CanExecute = nameof(CanCancel))]
    private void Cancel() => _cts?.Cancel();

    private bool CanCancel() => IsRunning;

    private void PushFolderToHistory(string folder)
    {
        _settingsService.PushFolder(_appSettings, folder);

        var existing = FolderHistory.FirstOrDefault(
            f => f.Equals(folder, StringComparison.OrdinalIgnoreCase));

        if (existing != null)
            FolderHistory.Move(FolderHistory.IndexOf(existing), 0);
        else
            FolderHistory.Insert(0, folder);

        while (FolderHistory.Count > SettingsService.MaxHistory)
            FolderHistory.RemoveAt(FolderHistory.Count - 1);
    }
}
