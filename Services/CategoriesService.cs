using Infoway.ShoeWorld.Models;
using Infoway.ShoeWorld.Repository;

namespace Infoway.ShoeWorld.UI.Services
{
    public class CategoriesService
    {
        private readonly ICommonRepository<Category> _categoriesRepository;

        public CategoriesService(ICommonRepository<Category> categoriesRepository)
        {
            _categoriesRepository = categoriesRepository;
        }

        // Get all categories
        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _categoriesRepository.GetAllAsync();
        }

        // Get category details by ID
        public async Task<Category?> GetCategoryDetailsAsync(int id)
        {
            return await _categoriesRepository.GetDetailsAsync(id);
        }

        // Insert category
        public async Task<int> RegisterCategory(Category category)
        {
            return await _categoriesRepository.InsertAsync(category);
        }

        // Update category
        public async Task<int> ModifyCategory(Category category)
        {
            return await _categoriesRepository.UpdateAsync(category);
        }

        // Delete category
        public async Task<int> RemoveCategory(int id)
        {
            return await _categoriesRepository.DeleteAsync(id);
        }
    }
}