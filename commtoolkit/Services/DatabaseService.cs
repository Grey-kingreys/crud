using SQLite;
using commtoolkit.Models;

namespace commtoolkit.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;
        private readonly string _dbPath;

        public DatabaseService()
        {
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, "commtoolkit.db3");
        }

        private async Task InitAsync()
        {
            if (_database != null)
                return;

            _database = new SQLiteAsyncConnection(_dbPath);
            await _database.CreateTableAsync<Category>();
        }

        // CREATE
        public async Task<int> AddCategoryAsync(Category category)
        {
            await InitAsync();
            category.CreatedAt = DateTime.Now;
            category.UpdatedAt = DateTime.Now;
            return await _database!.InsertAsync(category);
        }

        // READ ALL
        public async Task<List<Category>> GetCategoriesAsync()
        {
            await InitAsync();
            return await _database!.Table<Category>().OrderBy(c => c.Name).ToListAsync();
        }

        // READ ONE
        public async Task<Category?> GetCategoryAsync(int id)
        {
            await InitAsync();
            return await _database!.Table<Category>().Where(c => c.Id == id).FirstOrDefaultAsync();
        }

        // UPDATE
        public async Task<int> UpdateCategoryAsync(Category category)
        {
            await InitAsync();
            category.UpdatedAt = DateTime.Now;
            return await _database!.UpdateAsync(category);
        }

        // DELETE
        public async Task<int> DeleteCategoryAsync(Category category)
        {
            await InitAsync();
            return await _database!.DeleteAsync(category);
        }

        // DELETE BY ID
        public async Task<int> DeleteCategoryAsync(int id)
        {
            await InitAsync();
            var category = await GetCategoryAsync(id);
            if (category != null)
                return await _database!.DeleteAsync(category);
            return 0;
        }

        // SEARCH
        public async Task<List<Category>> SearchCategoriesAsync(string searchText)
        {
            await InitAsync();
            return await _database!.Table<Category>()
                .Where(c => c.Name.Contains(searchText) || c.Description.Contains(searchText))
                .ToListAsync();
        }
    }
}
