using System.ComponentModel.DataAnnotations;

namespace P_0011_PassData_View_Controller_Using_Model.Models
{
    public class RegistrationViewModel
    {
        public int Id { get; set; }
        public required string  Username { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }
        public int Age { get; set; }


    }
}
