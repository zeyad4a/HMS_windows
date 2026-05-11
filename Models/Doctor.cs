namespace HMS_WinForms.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public int? SpecializationId { get; set; }
        public string SpecializationName { get; set; } = "";
        public decimal Fees { get; set; }
    }
}
