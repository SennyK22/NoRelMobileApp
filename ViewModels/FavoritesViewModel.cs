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
    public class FavoritesViewModel : BaseViewModel
    {
        private readonly NotesRepository _repo;

        public ObservableCollection<Note> FavoriteNotes { get; set; }

        public ICommand OpenNoteCommand { get; }

        public FavoritesViewModel(NotesRepository repo)
        {
            _repo = repo;
            OpenNoteCommand = new Command<Note>(OpenNote);
            FavoriteNotes = new ObservableCollection<Note>(_repo.GetFavorites());
        }

        private async void OpenNote(Note note)
        {
            var param = new Dictionary<string, object> { ["Note"] = note };
            await Shell.Current.GoToAsync(nameof(EditorPage), param);
        }
        public void Reload()
        {
            FavoriteNotes = new ObservableCollection<Note>(_repo.GetFavorites());
            OnPropertyChanged(nameof(FavoriteNotes));
        }
    }
}
