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

    public async Task<(List<Category> Items, int TotalCount)> GetPageAsync(
        int page, int pageSize, bool descending)
    {
        var query = _db.Categories.AsNoTracking();
        var total = await query.CountAsync();

        var ordered = descending
            ? query.OrderByDescending(c => c.Name).ThenBy(c => c.Id)
            : query.OrderBy(c => c.Name).ThenBy(c => c.Id);

        var items = await ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public Task<int> CountAsync()
    {
        return _db.Categories.CountAsync();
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
