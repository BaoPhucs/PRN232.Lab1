namespace PRN232.Lab3.StudentService.Services.Models.Business
{
    public class PagedBo<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalItems { get; set; }
    }
}
