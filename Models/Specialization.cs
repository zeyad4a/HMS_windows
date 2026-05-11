namespace HMS_WinForms.Models
{
    public class Specialization
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public override string ToString() => Name;
    }
}
