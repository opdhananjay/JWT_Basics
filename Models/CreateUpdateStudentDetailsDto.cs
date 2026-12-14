namespace WebApp.Models
{
    public sealed class CreateUpdateStudentDetailsDto
    {
        public int? Id { get; set; }
        public string FName { get; set; } = string.Empty;
        public string MName { get; set; } = string.Empty;
        public string LName { get; set; } = string.Empty;
        public string Roll { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}
