namespace WebApp.Models
{
    public class StudentGradesDto
    {
        public int GradeId { get; set; }
        public int StundentId { get; set; }
        public string Subject { get; set; }
        public Decimal Marks { get; set; }
        public string Grade { get; set; }
    }
}
