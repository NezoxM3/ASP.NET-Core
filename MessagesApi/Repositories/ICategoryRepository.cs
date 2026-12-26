using MessagesApi.Models;

namespace MessagesApi.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetPageAsync(
        int page, int pageSize, bool descending, string? search);

    Task<int> CountAsync(string? search);

    Task<Category?> GetByIdAsync(int id);

    Task<Category> AddAsync(Category category);

    Task UpdateAsync(Category category);

    Task DeleteAsync(Category category);
}
