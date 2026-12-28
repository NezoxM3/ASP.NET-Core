using MessagesApi.Models;

namespace MessagesApi.Services;

public interface ICategoryService
{
    Task<PagedResult<Category>> GetPageAsync(int page, bool descending, string? search);

    Task<Category?> GetByIdAsync(int id);

    Task<Category> CreateAsync(string name);

    Task<Category?> UpdateAsync(int id, string name);

    Task<Category?> SetImageAsync(int id, Stream content, string fileName);

    Task<bool> DeleteAsync(int id);
}
