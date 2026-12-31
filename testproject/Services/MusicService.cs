using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using testproject.Models;

namespace testproject.Services
{
    public record SearchResult(List<Track> Data);
    public record Track(long Id, string Title, int Duration, string Preview, Artist Artist, Album Album);
    public record Artist(string Name);
    public record Album(string Title, string Cover_Medium);
    internal class MusicService
    {
        static readonly HttpClient http = new();
        public async Task<List<Track>> SearchAsync(string text)
        {
            var url = $"https://api.deezer.com/search?q={Uri.EscapeDataString(text)}";
            var result = await http.GetFromJsonAsync<SearchResult>(url);
            return result?.Data ?? new();
        }
        public static Song ToSong(Track track) => new()
        {
            Name = track.Title,
            Artist = track.Artist?.Name ?? string.Empty,
            Icon = track.Album?.Cover_Medium ?? string.Empty,
            Duration = track.Duration // Match Song.Duration's type (int, TimeSpan, or string)
            //GenreKeys = new List<string>()
        };
    }
}
 