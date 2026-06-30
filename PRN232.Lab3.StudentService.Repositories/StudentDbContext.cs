using Microsoft.EntityFrameworkCore;
using PRN232.Lab3.StudentService.Repositories.Entity;
using System.Text;

namespace PRN232.Lab3.StudentService.Repositories
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Students (Hợp nhất danh sách lớp, chuẩn hóa 50 sinh viên)
            var rawNames = new Dictionary<int, string>
            {
                { 1, "Hồ Trương Thanh Hòa" }, { 2, "Lưu Quang Huy" }, { 3, "Phan Nguyễn Thanh Hiếu" },
                { 4, "Hoàng Văn Dũng" }, { 5, "Nguyễn Quốc Đạt" }, { 6, "Nguyễn Quang Khải" },
                { 7, "Lê Việt Dũng" }, { 8, "Bùi Khánh Duy" }, { 9, "Hoàng Anh Đức" },
                { 10, "Nguyễn Duy Ninh" }, { 11, "Nguyễn Hữu Thành" }, { 12, "Nguyễn Hoài Ân" },
                { 13, "Phan Thị Hậu" }, { 14, "Nguyễn Đàm Chấn Đức" }, { 15, "Nguyễn Nam Thịnh" },
                { 16, "Đặng Nhựt Trường" }, { 17, "Hồ Trọng Trí" }, { 18, "Thái Hoàng Nam" },
                { 19, "Ngô Thành Đạt" }, { 20, "Nguyễn Trung Nguyên" }, { 21, "Hồ Sỹ Thắng" },
                { 22, "Đặng Trường Huy" }, { 23, "Nguyễn Bảo Phúc" }, { 24, "Nguyễn Đạo Thiện" },
                { 25, "Huỳnh Tuấn Kiệt" }, { 26, "Nguyễn Minh Thái" }, { 27, "Nguyễn Trần Quang Vinh" },
                { 28, "Tạ Hiểu Nhân" }, { 29, "Lê Chí Thuận" }, { 30, "Lê Xuân Thọ" },
                { 31, "Vũ Ngọc Phương Linh" }, { 32, "Nguyễn Tiến Phát" }, { 33, "Nguyễn Hoàng Kha" },
                { 34, "Trần Phú Thịnh" }, { 35, "Mai Văn Thành" }, { 36, "Trần Nhất Chính" },
                { 37, "Quản Bá Thành" }, { 38, "Nguyễn Quốc Tài" }, { 39, "Hoàng Nguyễn Thế Vinh" },
                { 40, "Nguyễn Hồ Trường Thành" }, { 41, "Trần Tùng Bách" }, { 42, "Huỳnh Tấn Dương" },
                { 43, "Nguyễn Hữu Anh" }, { 44, "Nguyễn Tuấn Kiệt" }, { 45, "Uông Tuấn Vũ" },
                { 46, "Trần Ngọc Hân" }, { 47, "Ngô Đăng Quang" }, { 48, "Nguyễn Thành Thiên" },
                { 49, "Vũ Thanh Tùng" }, { 50, "Lê Minh Tuấn" }
            };

            var students = new List<Student>();
            foreach (var kvp in rawNames)
            {
                students.Add(new Student
                {
                    StudentId = kvp.Key,
                    StudentCode = $"SE{18000 + kvp.Key:D5}",
                    FullName = kvp.Value,
                    Email = GenerateFptEmail(kvp.Value, kvp.Key),
                    DateOfBirth = new DateTime(2004, 5, 15).AddDays(kvp.Key).ToUniversalTime()
                });
            }
            modelBuilder.Entity<Student>().HasData(students);
        }

        // Phương thức bổ trợ sinh cấu trúc email FPT theo đúng quy tắc định danh của trường
        private static string GenerateFptEmail(string fullName, int id)
        {
            if (id == 23) return "phucnb1@fpt.edu.vn"; // Giữ nguyên email thực tế của Nguyễn Bảo Phúc

            string unsignedName = ConvertToUnsigned(fullName).ToLower();
            string[] parts = unsignedName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) return $"{unsignedName}{id}@fpt.edu.vn";

            string mainName = parts[parts.Length - 1]; // Tên chính
            var initials = new StringBuilder();
            for (int i = 0; i < parts.Length - 1; i++)
            {
                initials.Append(parts[i][0]); // Ký tự đầu của họ và tên đệm
            }

            return $"{mainName}{initials}{id}@fpt.edu.vn";
        }

        private static string ConvertToUnsigned(string text)
        {
            string[] arr1 = new string[] { "á", "à", "ả", "ã", "ạ", "â", "ấ", "ầ", "ẩ", "ẫ", "ậ", "ă", "ắ", "ằ", "ẳ", "ẵ", "ặ",
                "đ", "é", "è", "ẻ", "ẽ", "ẹ", "ê", "ế", "ề", "ể", "ễ", "ệ", "í", "ì", "ỉ", "ĩ", "ị", "ó", "ò", "ỏ", "õ", "ọ",
                "ô", "ố", "ồ", "ổ", "ỗ", "ộ", "ă", "ắ", "ằ", "ẳ", "ẵ", "ặ", "ú", "ù", "ủ", "ũ", "ụ", "ư", "ứ", "ừ", "ử", "ữ", "ự", "ý", "ỳ", "ỷ", "ỹ", "ỵ" };
            string[] arr2 = new string[] { "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a",
                "d", "e", "e", "e", "e", "e", "e", "e", "e", "e", "e", "e", "i", "i", "i", "i", "i", "o", "o", "o", "o", "o",
                "o", "o", "o", "o", "o", "o", "a", "a", "a", "a", "a", "a", "u", "u", "u", "u", "u", "u", "u", "u", "u", "u", "u", "y", "y", "y", "y", "y" };
            for (int i = 0; i < arr1.Length; i++)
            {
                text = text.Replace(arr1[i], arr2[i]);
                text = text.Replace(arr1[i].ToUpper(), arr2[i].ToUpper());
            }
            return text;
        }
    }
}
