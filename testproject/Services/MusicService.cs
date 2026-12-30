using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http.Json;

namespace testproject.Services
{
    public record SearchResult(List<Track> Data);
    public record Track(long Id, string Title, string Preview, Artist Artist, Album Album);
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
    }
}
