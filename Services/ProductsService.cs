using Infoway.ShoeWorld.Models;
using Infoway.ShoeWorld.Repository;

namespace Infoway.ShoeWorld.UI.Services
{
    public class ProductsService
    {
        private readonly ICommonRepository<Product> _productRepository;

        public ProductsService(ICommonRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _productRepository.GetAllAsync();
        }
        public async Task<Product> GetProductDetailsAsync(int id)
        {
            return await _productRepository.GetDetailsAsync(id);
        }
        public async Task<int> RegisterProduct(Product product)
        {
            return await _productRepository.InsertAsync(product);
        }
        public async Task<int> ModifyProduct(Product product)
        {
            return await _productRepository.UpdateAsync(product);
        }
        public async Task<int> RemoveProduct(int id)
        {
            return await _productRepository.DeleteAsync(id);
        }
    }

}
