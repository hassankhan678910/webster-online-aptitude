using System.ComponentModel.DataAnnotations;

namespace OnlineApptitudeTest.Data
{
    public class TestResult
    {
        [Key]
        public int Id { get; set; }

        public int Candidatename { get; set; }

        public int password { get; set; }
        public int contact { get; set; }
        public int Percentage { get; set; }

        public string Result { get; set; } 


    }
}
