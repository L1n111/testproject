using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using testproject.Models;
using testproject.Services;
using System.Threading.Tasks;
using System.Linq;
using System.Windows.Input;

namespace testproject.ViewModels
{
    internal class CoLViewViewModel : ViewModelBase
    {
        readonly MusicService music = new();
        public ObservableCollection<Track> SearchResults { get; } = new();
        public string SearchText { get; set; } = "";
        public ICommand SearchCommand { get; }
        public ICommand AddSongCommand { get; set; }
        public ICommand RemoveSongCommand { get; set; }
        public ICommand AddTrackCommand { get; set; }

        public string UserUid => DataRepo.CurrentUserUid ?? "Not logged in";

        public CoLViewViewModel()
        {
            LoadSongs();
            AddSongCommand = new Command<Song>(AddSongAsync);
            RemoveSongCommand = new Command<Song>(RemoveSong);
            AddTrackCommand = new Command<Track>(async track => await AddTrackToSongsAsync(track));
            SearchCommand = new Command(async () => await Search());
        }
        public ObservableCollection<Song> Songs { get; set; } = new ObservableCollection<Song>();
        public void LoadSongs()
        {
            Songs.Clear();
            if (DataRepo.songlst == null) return;
            foreach (var song in DataRepo.songlst)
            {
                Songs.Add(song);
            }
        }
        async Task Search()
        {
            if (string.IsNullOrEmpty(SearchText)) return;
            try
            {
                var tracks = await music.SearchAsync(SearchText);
                SearchResults.Clear();
                foreach (var t in tracks) SearchResults.Add(t);
            }
            catch(HttpRequestException)
            {
                //
            }
        }
        private async Task AddTrackToSongsAsync(Track? track)
        {
            if (track is null) return;

            Song song = MusicService.ToSong(track);

            bool exists = Songs.Any(s =>
                string.Equals(s.Name, song.Name, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(s.Artist, song.Artist, StringComparison.OrdinalIgnoreCase));

            if (exists) return;

            AddSongAsync(song);
            await DataRepo.AddUserSongAsync(UserUid, song);
        }

        private async void AddSongAsync(Song song)
        {
            await DataRepo.AddSongAsync(song);
            Songs.Add(song);
        }

        private async void RemoveSong(Song song)
        {
            await DataRepo.RemoveUserSongAsync(UserUid, song);
            await DataRepo.RemoveSongAsync(song);
            Songs.Remove(song);
        }
    }
}
