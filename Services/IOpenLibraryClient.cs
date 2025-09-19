using OpenLibraryMvc.Models;

namespace OpenLibraryMvc.Services
{
    public interface IOpenLibraryClient
    {
        Task<IEnumerable<BookViewModel>> SearchAsync(string query);
    }
}
