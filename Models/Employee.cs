using System.ComponentModel.DataAnnotations;

namespace Home_Simulation_3.Models
{
    public class Employee : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullAdress { get; set; }

        [Required]
        public string ImageUrl { get; set; }

        public int PositionId { get; set; }

        public Position? Position { get; set; }
    }
}