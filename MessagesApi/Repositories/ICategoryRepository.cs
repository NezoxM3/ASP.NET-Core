using MessagesApi.Models;

namespace MessagesApi.Repositories;

public interface ICategoryRepository
{
    Task<(List<Category> Items, int TotalCount)> GetPageAsync(
        int page, int pageSize, bool descending);

    Task<int> CountAsync();

    Task<Category?> GetByIdAsync(int id);

    Task<Category> AddAsync(Category category);

    Task UpdateAsync(Category category);

    Task DeleteAsync(Category category);
}
