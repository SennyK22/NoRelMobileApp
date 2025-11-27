using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using NoRel.Models;
using NoRel.Services;
using NoRel.Views;

namespace NoRel.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        private readonly NotesRepository _repo;

        public ObservableCollection<Note> Notes { get; set; } = new();
        public ObservableCollection<Note> FilteredNotes { get; set; } = new();

        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                ApplyFilter();
            }
        }

        public ICommand CreateNoteCommand { get; }
        public ICommand OpenNoteCommand { get; }
        public ICommand OpenFavoritesCommand { get; }

        public HomeViewModel(NotesRepository repo)
        {
            _repo = repo;
            CreateNoteCommand = new Command(CreateNew);
            OpenNoteCommand = new Command<Note>(OpenNote);
            OpenFavoritesCommand = new Command(OpenFavorites);

            Load();
        }

        private void Load()
        {
            var data = _repo.GetAll();

            if (!data.Any())
            {
                _repo.Add(new Note
                {
                    Title = "Pierwsza notatka",
                    Content = "To jest test",
                    Tags = new() { "test" }
                });

                data = _repo.GetAll();
            }

            Notes.Clear();

            foreach (var note in data)
                Notes.Add(note);

            ApplyFilter();
        }
        public void Reload()
        {
            var data = _repo.GetAll();

            Notes.Clear();
            foreach (var note in data)
                Notes.Add(note);

            ApplyFilter();
        }

        private void ApplyFilter()
        {
            FilteredNotes = new ObservableCollection<Note>();

            IEnumerable<Note> source = string.IsNullOrWhiteSpace(SearchText)
                ? Notes
                : _repo.Search(SearchText);

            foreach (var n in source)
                FilteredNotes.Add(n);

            OnPropertyChanged(nameof(FilteredNotes));
        }

        private async void CreateNew()
        {
            await Shell.Current.GoToAsync(nameof(EditorPage));
        }

        private async void OpenNote(Note note)
        {
            var param = new Dictionary<string, object>
            {
                ["Note"] = note
            };

            await Shell.Current.GoToAsync(nameof(EditorPage), param);
        }

        private async void OpenFavorites()
        {
            await Shell.Current.GoToAsync(nameof(FavoritesPage));
        }
    }
}
