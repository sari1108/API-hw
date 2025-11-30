using StoreApi.DTO;
using StoreApi.Repositories;

namespace StoreApi.Services
{
    public class ProductService
    {
        protected ProductRepository _repository=new ProductRepository();

        public List<ProductDto> GetAllProducts()
        {
            return _repository.GetAllProductDTO();
        }

        public dynamic GetProductById(int id)
        {
            return _repository.GetProductByIdDTO(id);
        }
        public bool AddProductDto(ProductDto product)
        {
            return _repository.AddProductDto(product);
        }
        public bool deleteProductDto(int id)
        {
            return _repository.deleteProductDto(id);
        }
        public bool updateProductdto(ProductDto product,int id)
        {
            return _repository.updateProductdto(product,id);
        }
        public bool changeIsDeleted(int id)
        {
            return _repository.changeIsDeleted(id);
        }
    }
}
