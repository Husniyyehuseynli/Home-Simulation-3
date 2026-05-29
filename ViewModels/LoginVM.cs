using System.ComponentModel.DataAnnotations;

namespace Home_Simulation_3.ViewModels
{
    public class LoginVM
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }
}