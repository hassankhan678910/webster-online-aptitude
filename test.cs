using System.ComponentModel.DataAnnotations;

namespace OnlineApptitudeTest.Data
{
    public class test
    {
        [Key]
        public int id { get; set; }
        public string TestCategory { get; set; }

        public int marks { get; set; }
        public string question { get; set; }
        public string option_a {get;set;}
        public string option_b { get; set; }
        public string option_c { get; set; }
        public string option_d { get; set; }
        public string correct_option { get; set; }

    }
}
