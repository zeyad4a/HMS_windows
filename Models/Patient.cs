namespace HMS_WinForms.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Gender { get; set; } = "";
        public int Age { get; set; }
    }
}
