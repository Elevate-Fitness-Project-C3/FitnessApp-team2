namespace FitnessProfileService.Common.Responses
{
    public class PaginatedResult<T>
    {
        public IEnumerable<T> Items { get; }
        public int PageNumber { get; }
        public int PageSize { get; }
        public bool HasNextPage { get; }

        public PaginatedResult(
            IEnumerable<T> items,
            int pageNumber,
            int pageSize,
            bool hasNextPage)
        {
            Items = items;
            PageNumber = pageNumber;
            PageSize = pageSize;
            HasNextPage = hasNextPage;
        }
    }
}
