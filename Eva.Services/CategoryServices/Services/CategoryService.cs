using Eva.Domain;
using Eva.Domain._Entities;
using Eva.Services.CategoryServices.Services.Interfaces;
using Eva.Services.PagniationServices;

namespace Eva.Services.CategoryServices.Services
{
    internal class CategoryService : ICategoryServices
    {

        public CategoryService(IUnitOfWork unitOfWork,IPaginatedData<Categories> paginatedData)
        {
            UnitOfWork = unitOfWork;
            PaginatedData = paginatedData;
        }

        public IUnitOfWork UnitOfWork { get; }
        public IPaginatedData<Categories> PaginatedData { get; }

        public Task<int> Add(Categories categories)
        {


             UnitOfWork.GetRepository<Categories>().Add(categories);

            return UnitOfWork.CompeleteAsync();
        }

        public Task<int> Delete(int id)
        {
             UnitOfWork.GetRepository<Categories>().Delete(id);
            return UnitOfWork.CompeleteAsync();

        }

        public IEnumerable<Categories> GetAll(int pageSize = 5, int pageNumber = 1)
        {
            return PaginatedData.GetPaginatedData(UnitOfWork.GetRepository<Categories>().GetAll().AsQueryable(),pageSize,pageNumber);
        }

        public Categories GetById(int id)
        {

            return UnitOfWork.GetRepository<Categories>().GetById(id);
        }

        public Task<int> Update(Categories entity)
        {
             UnitOfWork.GetRepository<Categories>().Update(entity);
            return UnitOfWork.CompeleteAsync();

        }
    }
}