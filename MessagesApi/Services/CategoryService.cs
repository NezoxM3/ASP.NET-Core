using MessagesApi.Models;
using MessagesApi.Repositories;

namespace MessagesApi.Services;

public class CategoryService : ICategoryService
{
    public const int PageSize = 5;

    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<Category>> GetPageAsync(
        int page, bool descending, string? search)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();

        var total = await _repository.CountAsync(search);
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));

        page = Math.Clamp(page, 1, totalPages);

        var items = await _repository.GetPageAsync(page, PageSize, descending, search);

        return new PagedResult<Category>
        {
            Items = items,
            Page = page,
            PageSize = PageSize,
            TotalCount = total,
            TotalPages = totalPages
        };
    }

    public Task<Category?> GetByIdAsync(int id)
    {
        return _repository.GetByIdAsync(id);
    }

    public async Task<Category> CreateAsync(string name)
    {
        var now = DateTime.UtcNow;
        var category = new Category
        {
            Name = name.Trim(),
            CreatedAt = now,
            UpdatedAt = now
        };
        return await _repository.AddAsync(category);
    }

    public async Task<Category?> UpdateAsync(int id, string name)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null)
        {
            return null;
        }

        category.Name = name.Trim();
        category.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(category);
        return category;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null)
        {
            return false;
        }

        await _repository.DeleteAsync(category);
        return true;
    }
}
