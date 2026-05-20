using System.Collections.Generic;

namespace PRN232.Lab1.Services.Models.Response
{
    public class PagedResponse<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public PaginationMetadata Pagination { get; set; } = new PaginationMetadata();
    }
}
