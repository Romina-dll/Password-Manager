namespace passwordManager.Models
{
    public class PasswordEntry
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Category { get; set; } = string.Empty;

        public string App { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string EncryptedPassword { get; set; } = string.Empty;
    }
}