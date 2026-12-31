


namespace _4EPlatform.Application.Helpers.FileReader
{
    public class TxtFileReader : IFileReader
    {
        public async Task<string> ReadAsync(IFormFile file)
        {
            using var reader = new StreamReader(file.OpenReadStream());
            return await reader.ReadToEndAsync();
        }
    }
}
