using MessagesApi.Data;
using MessagesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MessagesApi.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _db;

    public CategoryRepository(AppDbContext db)
    {
        _db = db;
    }

    private IQueryable<Category> Filter(string? search)
    {
        var query = _db.Categories.AsNoTracking();

        if (!string.IsNullOrEmpty(search))
        {
            var term = search.ToLowerInvariant();
            query = query.Where(c => AppDbContext.LowerUk(c.Name).Contains(term));
        }

        return query;
    }

    public Task<int> CountAsync(string? search)
    {
        return Filter(search).CountAsync();
    }

    public Task<List<Category>> GetPageAsync(
        int page, int pageSize, bool descending, string? search)
    {
        var query = Filter(search);

        var ordered = descending
            ? query.OrderByDescending(c => AppDbContext.LowerUk(c.Name)).ThenBy(c => c.Id)
            : query.OrderBy(c => AppDbContext.LowerUk(c.Name)).ThenBy(c => c.Id);

        return ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public Task<Category?> GetByIdAsync(int id)
    {
        return _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Category> AddAsync(Category category)
    {
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return category;
    }

    public async Task UpdateAsync(Category category)
    {
        _db.Categories.Update(category);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
    }
}
