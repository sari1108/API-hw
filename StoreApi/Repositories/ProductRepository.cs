using StoreApi.Data;
using StoreApi.DTO;
using StoreApi.Models;
using System.Linq.Expressions;

namespace StoreApi.Repositories
{
    public class ProductRepository
    {
        StoreContext context=StoreContextFactory.CreateContext();

        public List<ProductDto> GetAllProductDTO() 
        {
            var productlist = context.product.Select(a => new ProductDto {id=a.id, name = a.name, price = a.price, categoryId=a.categoryId }).ToList();
            return productlist;
        }

        public List<ProductDto> GetProductByIdDTO(int id) 
        { 
            return context.product.Select(a => new ProductDto { id = a.id, name = a.name, price = a.price ,categoryId= a.categoryId }).
                Where(a=>a.id==id).ToList();
        }

        public bool AddProductDto(ProductDto productDto)
        {
            try
            {
                Product product = new Product()
                {
                    name = productDto.name,
                    price = productDto.price,
                    isDeleted = false,
                    categoryId=productDto.categoryId
                };
                context.product.Add(product);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }
        public bool deleteProductDto(int id)
        {
            try
            {
                var productToDelete = context.product.Find(id) ;
                if (productToDelete != null) 
                {
                    context.product.Remove(productToDelete);
                    context.SaveChanges();
                    return true;
                }
                else return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        public bool updateProductdto(ProductDto productDto,int id) 
        {
            try
            {
                var productToChange = context.product.Find(id);
                productToChange.name = productDto.name;
                productToChange.price = productDto.price;
                productToChange.categoryId = productDto.categoryId;
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        public bool changeIsDeleted(int id) { 
        try
            {
                var productToChange = context.product.Find(id);
                productToChange.isDeleted = true;
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }
    }
}
