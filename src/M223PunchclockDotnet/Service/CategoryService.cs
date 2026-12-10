using M223PunchclockDotnet.Model;
using Microsoft.EntityFrameworkCore;

namespace M223PunchclockDotnet.Service
{
    public class CategoryService
    {
        private DatabaseContext _databaseContext;

        public CategoryService(DatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }

        public Task<List<Category>> FindAll()
        {
            return _databaseContext.Categories.ToListAsync();
        }

        public async Task<Category?> FindById(int id)
        {
            return await _databaseContext.Categories.FindAsync(id);
        }

        public async Task<Category> AddCategory(Category category)
        {
            _databaseContext.Categories.Add(category);
            await _databaseContext.SaveChangesAsync();

            return category;
        }

        public async Task<Category?> UpdateCategory(int id, Category updatedCategory)
        {
            var category = await _databaseContext.Categories.FindAsync(id);
            if (category == null)
            {
                return null;
            }

            category.Title = updatedCategory.Title;

            await _databaseContext.SaveChangesAsync();

            return category;
        }

        public Task<bool> IsInUse(int id)
        {
            return _databaseContext.Entries.AnyAsync(entry => entry.CategoryId == id);
        }

        public async Task<Category> DeleteCategory(Category category)
        {
            _databaseContext.Categories.Remove(category);
            await _databaseContext.SaveChangesAsync();

            return category;
        }

    }
}