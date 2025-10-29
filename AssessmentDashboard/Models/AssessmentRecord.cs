using System.ComponentModel.DataAnnotations;

namespace AssessmentDashboard.Models
{
    public class AssessmentRecord
    {
        [Key]
        public int? Id { get; set; }
        public string? StudentName { get; set; } = string.Empty;
        public string? StudentId { get; set; } = string.Empty;
        public string? Class { get; set; } = string.Empty;
        public string? AssessmentName { get; set; } = string.Empty;
        public double Score { get; set; }
        public double MaxScore { get; set; }
        public DateTime Date { get; set; }


        public double Percentage => MaxScore == 0 ? 0 : (Score / MaxScore) * 100;
    }
}
