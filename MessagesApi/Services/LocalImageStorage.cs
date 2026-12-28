namespace MessagesApi.Services;

public class LocalImageStorage : IImageStorage
{
    private const string UrlFolder = "/uploads/categories";

    private readonly string _directory;

    public LocalImageStorage(IWebHostEnvironment env)
    {
        var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
        _directory = Path.Combine(webRoot, "uploads", "categories");
    }

    public async Task<string> SaveAsync(Stream content, string fileName)
    {
        Directory.CreateDirectory(_directory);

        var name = Guid.NewGuid().ToString("N") + Path.GetExtension(fileName).ToLowerInvariant();

        await using var file = File.Create(Path.Combine(_directory, name));
        await content.CopyToAsync(file);

        return $"{UrlFolder}/{name}";
    }

    public void Delete(string imagePath)
    {
        var path = Path.Combine(_directory, Path.GetFileName(imagePath));
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
