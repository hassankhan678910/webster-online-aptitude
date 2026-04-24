using System.ComponentModel.DataAnnotations;

namespace OnlineApptitudeTest.Data
{
    public class candidate
    {
        [Key]
        public int Id { get; set; }

public string name { get; set; }

        public string dob { get; set; }

        public string email { get; set; }

        public string pnumber { get; set; }

        public string education { get; set; }

        public string workexp { get; set; }


        public string username { get; set; }
        public string password { get; set; }

        public string status { get; set; }
        public string result { get; set; }
    }
}
