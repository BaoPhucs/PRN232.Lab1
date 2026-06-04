using System;

namespace PRN232.Lab2.Services.Models.Business
{
    public class SubjectBo
    {
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; } = "";
        public string SubjectName { get; set; } = "";
        public int Credit { get; set; }
    }
}
