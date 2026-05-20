using System.Collections.Generic;

namespace PRN232.Lab1.Services.Models.Business
{
    public class PagedBo<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalItems { get; set; }
    }
}
