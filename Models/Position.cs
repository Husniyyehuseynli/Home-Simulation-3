using System.ComponentModel.DataAnnotations;

namespace Home_Simulation_3.Models
{
    public class Position : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public List<Employee>? Employees { get; set; }
    }
}