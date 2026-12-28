namespace MessagesApi.Services;

public interface IImageStorage
{
    Task<string> SaveAsync(Stream content, string fileName);

    void Delete(string imagePath);
}
