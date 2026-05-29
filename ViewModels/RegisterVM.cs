using System.ComponentModel.DataAnnotations;

namespace Home_Simulation_3.ViewModels
{
    public class RegisterVM
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}