using System.ComponentModel.DataAnnotations;
using System.Configuration;
namespace Emps.Models
{
   
    public class LoginViewModel
    {
        [Required(ErrorMessage ="Please enter your username")]
       // [EmailAddress(ErrorMessage ="Invalid email address")]
        
        public string Email { get; set; }

        [Required(ErrorMessage ="Please enter your password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }


    }
}
