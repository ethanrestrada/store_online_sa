using Common.Shared;
namespace Common.Shared
{
    public class PagedResult<T>
    {
        private T[] _items = [];
        public IEnumerable<T> Items
        {
            get => _items;
            set => _items = value?.ToArray() ?? [];
        }
        public int TotalCount
        {
            get; set;
        }
        public int PageNumber
        {
            get; set;
        }
        public int PageSize
        {
            get; set;
        }
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
    }
}