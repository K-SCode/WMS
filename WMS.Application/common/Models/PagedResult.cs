using System;
using System.Collections.Generic;
using System.Text;

namespace WMS.Application.common.Models
{
    public record PagedResult<T>(
        IReadOnlyCollection<T> Items,
        int Page,
        int PageSize,
        int TotalCount)
    {
        public int TotalPage => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
