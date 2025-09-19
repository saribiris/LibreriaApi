using System.Net.Http;
using System.Text.Json;
using OpenLibraryMvc.Models;

namespace OpenLibraryMvc.Services
{
    public class OpenLibraryClient : IOpenLibraryClient
    {
        private readonly HttpClient _httpClient;

        public OpenLibraryClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<BookViewModel>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return Enumerable.Empty<BookViewModel>();

            var url = $"search.json?q={Uri.EscapeDataString(query)}";
            var resp = await _httpClient.GetAsync(url);
            if (!resp.IsSuccessStatusCode) return Enumerable.Empty<BookViewModel>();

            await using var stream = await resp.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);
            if (!doc.RootElement.TryGetProperty("docs", out var docs)) return Enumerable.Empty<BookViewModel>();

            var list = new List<BookViewModel>();
            var count = 0;
            foreach (var item in docs.EnumerateArray())
            {
                if (count++ >= 20) break;
                var title = item.GetProperty("title").GetString();
                var authors = item.TryGetProperty("author_name", out var a) && a.ValueKind == JsonValueKind.Array ? a[0].GetString() : null;
                var year = item.TryGetProperty("first_publish_year", out var y) && y.ValueKind == JsonValueKind.Number ? y.GetInt32() : (int?)null;
                var coverId = item.TryGetProperty("cover_i", out var c) && c.ValueKind == JsonValueKind.Number ? c.GetInt32() : (int?)null;

                list.Add(new BookViewModel
                {
                    Title = title ?? "(no title)",
                    Author = authors ?? "(unknown)",
                    FirstPublishYear = year,
                    CoverId = coverId
                });
            }

            return list;
        }
    }
}
