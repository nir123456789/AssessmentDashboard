using AssessmentDashboard.Data;
using AssessmentDashboard.Models;
using CsvHelper;
using System.Globalization;

namespace AssessmentDashboard.Services
{
    public interface ICsvImporter
    {
         Task<int> ImportAsync(Stream csvStream, CancellationToken ct = default);
    }
    public class CsvImporter : ICsvImporter
    {
        private readonly AppDbContext _db;
        public CsvImporter(AppDbContext db) => _db = db;


        public async Task<int> ImportAsync(Stream csvStream, CancellationToken ct = default)
        {
            using var reader = new StreamReader(csvStream);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);


            // Expect CSV headers: StudentName,StudentId,AssessmentName,Score,MaxScore,Date
            var records = csv.GetRecords<AssessmentCsvModel>().ToList();


            var entities = records.Select(r => new AssessmentRecord
            {
                StudentName = r.StudentName,
                StudentId = r.StudentId,
                Class = r.Class,
                AssessmentName = r.AssessmentName,
                Score = r.Score,
                MaxScore = r.MaxScore,
                Date = r.Date,
                
            }).ToList();


            _db.AssessmentRecords.AddRange(entities);
            await _db.SaveChangesAsync(ct);
            return entities.Count;
        }
        public class AssessmentCsvModel
        {
            public string StudentName { get; set; } = string.Empty;
            public string StudentId { get; set; } = string.Empty;
            public string? Class { get; set; } = string.Empty;
            public string AssessmentName { get; set; } = string.Empty;
            
            public double Score { get; set; }
            public double MaxScore { get; set; }
            public DateTime Date { get; set; }
        }
    }
    }
