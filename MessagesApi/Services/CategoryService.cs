using MessagesApi.Models;
using MessagesApi.Repositories;

namespace MessagesApi.Services;

public class CategoryService : ICategoryService
{
    public const int PageSize = 5;

    private readonly ICategoryRepository _repository;
    private readonly IImageStorage _storage;

    public CategoryService(ICategoryRepository repository, IImageStorage storage)
    {
        _repository = repository;
        _storage = storage;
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

    public async Task<Category?> SetImageAsync(int id, Stream content, string fileName)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null)
        {
            return null;
        }

        var oldPath = category.ImagePath;

        var newPath = await _storage.SaveAsync(content, fileName);

        try
        {
            category.ImagePath = newPath;
            category.UpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(category);
        }
        catch
        {
            _storage.Delete(newPath);
            throw;
        }

        if (oldPath != null)
        {
            _storage.Delete(oldPath);
        }

        return category;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null)
        {
            return false;
        }

        var imagePath = category.ImagePath;

        await _repository.DeleteAsync(category);

        if (imagePath != null)
        {
            _storage.Delete(imagePath);
        }

        return true;
    }
}
