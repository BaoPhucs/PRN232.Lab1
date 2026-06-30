namespace PRN232.Lab3.IdentityService.Repositories.Entity
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "User"; // "Admin" or "User"
    }

    public class RefreshToken
    {
        public int Id { get; set; }
        public string Token { get; set; } = "";
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public bool IsRevoked { get; set; }
    }
}
