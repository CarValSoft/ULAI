using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ULAI.Models;
using ULAI.Services;

namespace ULAI.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly LexiconService _lexiconService;
    private readonly SymbolGenerator _symbolGenerator = new();
    private readonly TranslationService _translation = new();
    private readonly ValidationService _validation = new();
    private readonly ExportService _export = new();

    public ObservableCollection<UlaiEntry> Entries { get; } = new();
    public ObservableCollection<string> Logs { get; } = new();
    public List<string> Sections { get; } = new() { "Lexicon", "Proposals", "Translator", "Tests", "Versions", "Settings", "About ULAI" };

    public UlaiEntry DraftEntry { get; set; } = new();
    public UlaiEntry? SelectedEntry { get; set; }
    public string SelectedSection { get; set; } = "Lexicon";
    public string TranslatorInput { get; set; } = "Hola";
    public string TranslatorOutput { get; set; } = string.Empty;

    public ICommand CreateDraftCommand { get; }
    public ICommand ProposeCommand { get; }
    public ICommand AcceptCommand { get; }
    public ICommand TranslateCommand { get; }
    public ICommand RunAllTestsCommand { get; }
    public ICommand ExportJsonCommand { get; }
    public ICommand ExportMarkdownCommand { get; }

    public MainViewModel(string dataDir)
    {
        Directory.CreateDirectory(dataDir);
        var ledger = new LedgerService(dataDir);
        ledger.EnsureFile();
        _lexiconService = new LexiconService(dataDir, ledger, new EconomyScorer());

        foreach (var e in _lexiconService.LoadOrSeed()) Entries.Add(e);

        CreateDraftCommand = new RelayCommand(_ => CreateDraft());
        ProposeCommand = new RelayCommand(_ => ProposeSelected(), _ => SelectedEntry is not null);
        AcceptCommand = new RelayCommand(_ => AcceptSelected(), _ => SelectedEntry is not null);
        TranslateCommand = new RelayCommand(_ => Translate());
        RunAllTestsCommand = new RelayCommand(_ => RunAllTests());
        ExportJsonCommand = new RelayCommand(_ => _export.ExportJson(Path.Combine(dataDir, "export.json"), Entries.ToList()));
        ExportMarkdownCommand = new RelayCommand(_ => _export.ExportMarkdown(Path.Combine(dataDir, "export.md"), Entries.ToList()));
    }

    private void CreateDraft()
    {
        DraftEntry.Symbol = string.IsNullOrWhiteSpace(DraftEntry.Symbol) ? _symbolGenerator.GenerateNext(Entries) : DraftEntry.Symbol;
        Entries.Add(DraftEntry);
        Logs.Add($"create_entry: {DraftEntry.Symbol}");
        _lexiconService.Save(Entries.ToList());
        DraftEntry = new UlaiEntry();
        OnPropertyChanged(nameof(DraftEntry));
    }

    private void ProposeSelected() { if (SelectedEntry is null) return; SelectedEntry.Status = EntryStatus.proposal; _lexiconService.Save(Entries.ToList()); Logs.Add($"propose_entry: {SelectedEntry.Symbol}"); }
    private void AcceptSelected() { if (SelectedEntry is null) return; SelectedEntry.Status = EntryStatus.accepted; SelectedEntry.AcceptedAt = DateTime.UtcNow; _lexiconService.Save(Entries.ToList()); Logs.Add($"accept_entry: {SelectedEntry.Symbol}"); }

    private void Translate()
    {
        TranslatorOutput = TranslatorInput.Length <= 3 && Entries.Any(e => e.Symbol == TranslatorInput.Trim())
            ? _translation.UlaiToHuman(TranslatorInput, Entries)
            : _translation.HumanToUlai(TranslatorInput, Entries);
        OnPropertyChanged(nameof(TranslatorOutput));
    }

    private void RunAllTests()
    {
        var errors = _validation.ValidateLexicon(Entries.ToList());
        Logs.Add(errors.Count == 0 ? "Run All Tests: OK" : string.Join(" | ", errors));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Predicate<object?>? _can;
    public RelayCommand(Action<object?> execute, Predicate<object?>? can = null) { _execute = execute; _can = can; }
    public bool CanExecute(object? parameter) => _can?.Invoke(parameter) ?? true;
    public void Execute(object? parameter) => _execute(parameter);
    public event EventHandler? CanExecuteChanged { add { } remove { } }
}
