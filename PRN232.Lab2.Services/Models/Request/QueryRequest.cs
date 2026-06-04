using System;

namespace PRN232.Lab2.Services.Models.Request
{
    public class QueryRequest
    {
        public string? Search { get; set; }
        public string? Sort { get; set; }
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public string? Expand { get; set; }
        public string? Fields { get; set; }
    }
}
