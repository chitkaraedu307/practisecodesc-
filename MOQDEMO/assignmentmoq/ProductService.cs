using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignmentmoq
{



    public class ProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public string GetProductName(int id)
        {
            try
            {
                var product = _repository.GetProductById(id);
                return product?.Name ?? "Unknown";
            }
            catch (Exception)
            {
                return "Error";
            }
        }

        public List<string> GetAllProductNames()
        {
            var products = _repository.GetAllProducts();
            return products.Select(p => p.Name).ToList();
        }
    }

}

