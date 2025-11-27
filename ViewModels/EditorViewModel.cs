using LiteDB;
using NoRel.Models;
using NoRel.Services;
using NoRel.Views;
using System.Windows.Input;

namespace NoRel.ViewModels;

public class EditorViewModel : BaseViewModel, IQueryAttributable
{
    private readonly NotesRepository _repo;

    private Dictionary<string, string> _pendingFiles = new();

    private bool _isNew;

    private Note _note = new();
    public Note Note
    {
        get => _note;
        set
        {
            _note = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TagsInput));
        }
    }

    public string TagsInput
    {
        get => string.Join(", ", Note.Tags);
        set
        {
            Note.Tags = value?
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList()
                ?? new();
            OnPropertyChanged();
        }
    }

    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand ToggleFavoriteCommand { get; }
    public ICommand AddAttachmentCommand { get; }
    public ICommand DeleteAttachmentCommand { get; }
    public ICommand OpenAttachmentCommand { get; }


    public EditorViewModel(NotesRepository repo)
    {
        _repo = repo;
        SaveCommand = new Command(Save);
        DeleteCommand = new Command(Delete);
        ToggleFavoriteCommand = new Command(() =>
        {
            Note.IsFavorite = !Note.IsFavorite;
            OnPropertyChanged(nameof(Note));
        });
        AddAttachmentCommand = new Command(AddAttachment);
        DeleteAttachmentCommand = new Command<AttachmentRef>(DeleteAttachment);
        OpenAttachmentCommand = new Command<AttachmentRef>(OpenAttachment);

        ResetForNew();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Note", out var obj) && obj is Note existing)
        {
            Note = existing;
            _isNew = false;
        }
        else
        {
            ResetForNew();
        }
    }

    private void ResetForNew()
    {
        Note = new Note();
        _isNew = true;
    }

    private void Save()
    {
        if (_isNew)
            _repo.Add(Note);
        else
            _repo.Update(Note);

        foreach (var item in _pendingFiles)
            _repo.AddAttachment(Note, item.Value, Note.Attachments
                .First(a => a.Id == item.Key).MimeType);

        _pendingFiles.Clear();

        foreach (var att in Note.Attachments)
        {
            att.LocalPath = null;
        }

        Shell.Current.GoToAsync("..");
    }

    private async void Delete()
    {
        if (!_isNew)
            _repo.Delete(Note.Id);

        //await Shell.Current.GoToAsync(nameof(HomePage));
        await Shell.Current.GoToAsync("..");
    }

    private async void AddAttachment()
    {
        var file = await FilePicker.PickAsync();
        if (file == null) return;

        var temp = new AttachmentRef
        {
            Id = Guid.NewGuid().ToString(),
            FileName = file.FileName,
            MimeType = file.ContentType,
            LocalPath = file.FullPath
        };

        Note.Attachments.Add(temp);
    }
    private async void DeleteAttachment(AttachmentRef attachment)
    {
        bool confirm = await Shell.Current.DisplayAlert(
            "Usuń załącznik",
            $"Chcesz usunąć {attachment.FileName}?",
            "Usuń",
            "Anuluj");

        if (!confirm)
            return;

        // Jeśli jeszcze nie zapisany to usuń lokalny plik
        if (!string.IsNullOrEmpty(attachment.LocalPath))
        {
            Note.Attachments.Remove(attachment);
            return;
        }

        // Notatka zapisana więc usuń z DB
        _repo.DeleteAttachment(attachment);

        Note.Attachments.Remove(attachment);
        await Shell.Current.DisplayAlert("OK", "Załącznik usunięty", "OK");
    }
    private async void OpenAttachment(AttachmentRef attachment)
    {
        if (attachment == null) return;

        // Jeśli jeszcze nie zapisany to otwórz lokalny plik
        if (!string.IsNullOrEmpty(attachment.LocalPath))
        {
            await Launcher.OpenAsync(new OpenFileRequest
            {
                File = new ReadOnlyFile(attachment.LocalPath)
            });
            return;
        }

        // Notatka zapisana więc eksportuj z DB do temp i otwórz
        var path = await _repo.ExportAttachmentToTempAsync(attachment.Id, attachment.FileName);

        if (path == null)
        {
            await Shell.Current.DisplayAlert("Błąd", "Nie można otworzyć pliku", "OK");
            return;
        }

        await Launcher.OpenAsync(new OpenFileRequest
        {
            File = new ReadOnlyFile(path)
        });
    }

}
