using System.Xml.Serialization;

namespace PRN232.Lab3.Common.Models
{
    [XmlRoot("PagedResponse")]
    public class PagedResponse<T>
    {
        [XmlArray("Items")]
        public List<T> Items { get; set; } = new List<T>();
        public PaginationMetadata Pagination { get; set; } = new PaginationMetadata();
    }
}
