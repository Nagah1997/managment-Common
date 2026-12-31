

namespace _4EPlatform.Application.Helpers.FileReader
{
    public interface IFileReader
    {
        Task<string> ReadAsync(IFormFile file);
    }
}
