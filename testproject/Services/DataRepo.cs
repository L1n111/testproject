using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testproject.Models;

using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Repository;
using Firebase.Database;
using Firebase.Database.Query;

namespace testproject.Services
{
    internal class DataRepo
    {
        //firebase
        public static FirebaseAuthClient authConnectionClient;
        public static FirebaseClient fireBaseConnectionClient;
        public static string CurrentUserUid { get; set; }
        const string API_KEY = "AIzaSyBuhQdglMWqQ1urishNvvVAn5r33hu0HQQ";
        const string AUTH_DOMAIN = "song-search-4c7ce.firebaseapp.com";
        const string DB_DOMAIN = "https://song-search-4c7ce-default-rtdb.europe-west1.firebasedatabase.app";

        public static List<Song> songlst = new List<Song>();
        public static Dictionary<string, Genre> genres = new Dictionary<string, Genre>();
        public static void Init()
        {
            var config = new FirebaseAuthConfig()
            {
                ApiKey = API_KEY,
                AuthDomain = AUTH_DOMAIN,
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                }
            };
            authConnectionClient = new FirebaseAuthClient(config);

            fireBaseConnectionClient =
              new FirebaseClient(DB_DOMAIN,
              new FirebaseOptions
              {
                  AuthTokenAsyncFactory = () => Task.FromResult(authConnectionClient.User.Credential.IdToken)
              });

            /*AddGenreAsync("Rock", new Genre() { Name = "Rock", Icon = "*", Color = Colors.Blue });
            AddGenreAsync("Indie", new Genre() { Name = "Indie", Icon = "*", Color = Colors.Green });
            AddGenreAsync("Jazz", new Genre() { Name = "Jazz", Icon = "*", Color = Colors.Purple });
            AddGenreAsync("Rap", new Genre() { Name = "Rap", Icon = "*", Color = Colors.Red });
            AddGenreAsync("Shoegaze", new Genre() { Name = "Shoegaze", Icon = "*", Color = Colors.Orange });
            AddGenreAsync("AltRock", new Genre() { Name = "AltRock", Icon = "*", Color = Colors.Yellow });

            AddSongAsync(new Song() { Name = "Cherry Waves", Duration = 120, Artist = "Deftones", Icon = "cherrywaves.jpg", Genres = new List<Genre>() { genres["AltRock"], genres["Shoegaze"] } });
            AddSongAsync(new Song() { Name = "Be Quiet and Drive (Far Away)", Duration = 308, Artist = "Deftones", Icon = "bequietanddrive.jfif", Genres = new List<Genre>() { genres["AltRock"], genres["Shoegaze"] } });
            AddSongAsync(new Song() { Name = "Stressed Out", Duration = 202, Artist = "Twenty One Pilots", Icon = "stressedout.jfif", Genres = new List<Genre>() { genres["Indie"], genres["AltRock"] } });
            AddSongAsync(new Song() { Name = "gladiator", Duration = 175, Artist = "Kai Angel", Icon = "gladiator.png", Genres = new List<Genre>() { genres["Rap"], genres["Indie"] } });
            AddSongAsync(new Song() { Name = "Everlong", Duration = 250, Artist = "Foo Fighters", Icon = "everlong.jfif", Genres = new List<Genre>() { genres["Rock"], genres["AltRock"] } });
            AddSongAsync(new Song() { Name = "Do I Wanna Know?", Duration = 263, Artist = "Arctic Monkeys", Icon = "doiwannaknow.jfif", Genres = new List<Genre>() { genres["Indie"], genres["Rock"] } });
            AddSongAsync(new Song() { Name = "Alright", Duration = 219, Artist = "Kendrick Lamar", Icon = "alright.jpg", Genres = new List<Genre>() { genres["Rap"], genres["Jazz"] } });
            AddSongAsync(new Song() { Name = "Lose Yourself", Duration = 321, Artist = "Eminem", Icon = "loseyourself.jpg", Genres = new List<Genre>() { genres["Rap"], genres["Rock"] } });
            AddSongAsync(new Song() { Name = "The Less I Know The Better", Duration = 219, Artist = "Tame Impala", Icon = "thelessiknowthebetter.jpeg", Genres = new List<Genre>() { genres["Indie"], genres["AltRock"] } });
            AddSongAsync(new Song() { Name = "HUMBLE.", Duration = 177, Artist = "Kendrick Lamar", Icon = "humble.png", Genres = new List<Genre>() { genres["Rap"], genres["Indie"] } }); */
        }
        public static async Task LoadGenresAsync()
        {
            var genresData = await fireBaseConnectionClient
                .Child("genres")
                .OnceAsync<Genre>();

            genres.Clear();

            foreach (var item in genresData)
            {
                genres[item.Key] = item.Object;
            }
        }
        public static async Task LoadSongsAsync()
        {
            var songsData = await fireBaseConnectionClient
                .Child("users")
                .Child(CurrentUserUid)
                .Child("songs")
                .OnceAsync<Song>();

            songlst.Clear();

            foreach (var item in songsData)
            {
                var song = item.Object;
                song.Genres = song.GenreKeys
                    .Where(k => genres.ContainsKey(k))
                    .Select(k => genres[k])
                    .ToList();

                songlst.Add(song);
            }
        }

        public static async Task<string> AddUserSongAsync(string uid, Song song)
        {
            var songsRef = fireBaseConnectionClient
                .Child("users")
                .Child(uid)
                .Child("songs");

            var existing = await songsRef.OnceAsync<Song>();
            int nextIndex = 1;

            foreach (var entry in existing)
            {
                if (entry.Key.StartsWith("song_", StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(entry.Key.AsSpan(5), out int n) &&
                    n >= nextIndex)
                {
                    nextIndex = n + 1;
                }
            }

            string key = $"song_{nextIndex}";
            await songsRef.Child(key).PutAsync(song);
            return key;
        }

        public static async Task<bool> RemoveUserSongAsync(string uid, Song song)
        {
            var songsRef = fireBaseConnectionClient
                .Child("users")
                .Child(uid)
                .Child("songs");

            var existing = await songsRef.OnceAsync<Song>();

            foreach (var entry in existing)
            {
                if (entry.Object is not null &&
                    string.Equals(entry.Object.Name, song.Name, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(entry.Object.Artist, song.Artist, StringComparison.OrdinalIgnoreCase) &&
                    entry.Object.Duration == song.Duration)
                {
                    await songsRef.Child(entry.Key).DeleteAsync();
                    return true;
                }
            }

            return false;
        }

        public static async Task<bool> AddSongAsync(Song song)
        {
            songlst.Add(song);
            return true;
        }
        public static async Task<bool> RemoveSongAsync(Song song)
        {
            songlst.Remove(song);
            return true;
        }
        public static async void AddGenreAsync(string key, Genre genre)
        {
            genres.Add(key, genre);
        }
        public static Dictionary<string, Genre> GetGenresAsync()
        {
            return genres;
        }
        public static async Task<List<Song>> GetSongsAsync()
        {
            return songlst;
        }
        
    }
}
