namespace emps.Models
{
    public class UploadResultViewModel
    {
        
            // List of tuples containing the Employee object and the raw CSV line
            public List<(Employee Data, string RawLine)> Added { get; set; } = new();
            public List<(Employee Data, string RawLine)> Updated { get; set; } = new();
            public List<string> Invalid { get; set; } = new();
        }
    }

