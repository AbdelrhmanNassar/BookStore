using Eva.Domain._Entities;
using Eva.Services.Dto_s;
using Microsoft.AspNetCore.JsonPatch;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eva.Services.ProductServices.Interfaces
{
    //Can be replaced with generic service manager but in other time

    public interface IProductService
    {
        IEnumerable<ProductDto> GetAll();
        Product GetById(int id);
        Task<int> Add(Product entity);
        Task<int> Update(Product entity);
        Task<int> Delete(int id);
        Task<bool> PatchProductAsync(int id, JsonPatchDocument<Product> patchDoc);
    }
}
