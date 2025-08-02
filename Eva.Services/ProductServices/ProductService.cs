using Eva.Domain;
using Eva.Domain._Entities;
using Eva.Services.Dto_s;
using Eva.Services.ProductServices.Interfaces;
using Microsoft.AspNetCore.JsonPatch;

namespace Eva.Services.ProductServices
{
    internal class ProductService : IProductService
    {
        private readonly IUnitOfWork unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public Task<int> Add(Product entity)
        {


            unitOfWork.GetRepository<Product>().Add(entity);

            return unitOfWork.CompeleteAsync();
        }

        public Task<int> Delete(int id)
        {
            unitOfWork.GetRepository<Product>().Delete(id);
            return unitOfWork.CompeleteAsync();

        }

        public IEnumerable<ProductDto> GetAll()
        {
            return unitOfWork.GetRepository<Product>().GetAll().Select(P => new ProductDto()
            {
                Author = P.Author,
                CategoryName = P.Category.CategoryName,
                Description = P.Description,
                Price = P.Price ,
                Title = P.Title
            });
        }

        public Product GetById(int id)
        {

            return unitOfWork.GetRepository<Product>().GetById(id);
        }

        public async Task<bool> PatchProductAsync(int id, JsonPatchDocument<Product> patchDoc)
        {
            var repo = unitOfWork.GetRepository<Product>();
            var product = repo.GetById(id);
            if (product == null)
                return false;

            // Apply the patch directly
            patchDoc.ApplyTo(product);

            // Optionally: validate state here if needed

            repo.Update(product);
            return await unitOfWork.CompeleteAsync() > 0;

        }

        public Task<int> Update(Product entity)
        {
            unitOfWork.GetRepository<Product>().Update(entity);
            return unitOfWork.CompeleteAsync();

        }
    }
}