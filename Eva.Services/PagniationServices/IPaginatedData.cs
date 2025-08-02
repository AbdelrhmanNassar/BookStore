namespace Eva.Services.PagniationServices
{
    internal interface IPaginatedData<T>
    {

        public IQueryable<T> GetPaginatedData(IQueryable<T> Source, int PageSize, int PageNumber);
    }
}
