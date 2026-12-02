

namespace E_Commerce.Application.Common
{
    public class PaginatedResult<TEntity>
    {
        public PaginatedResult(int pageSize, int pageIndex, int count, IReadOnlyList<TEntity> data)
        {
            this.pageSize = pageSize;
            this.pageIndex = pageIndex;
            this.count = count;
            Data = data;
        }

        public int pageSize { get; }
        public int pageIndex { get; }
        public int count { get; }
        public IReadOnlyList<TEntity> Data{ get; }
    }
}
