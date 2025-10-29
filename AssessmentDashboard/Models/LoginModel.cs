using System.ComponentModel.DataAnnotations;

namespace AssessmentDashboard.Models
{
    public class LoginModel
    {
        
        public string SchoolName { get; set; }
        [Required(ErrorMessage = "Please enter the Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
       
    }
}
