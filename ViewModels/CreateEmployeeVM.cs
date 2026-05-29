using System.ComponentModel.DataAnnotations;

namespace Home_Simulation_3.ViewModels;
 public class CreateEmployeeVM
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullAdress { get; set; }

    [Required]
    public string ImageUrl { get; set; }

    [Required]
    public int PositionId { get; set; }
}
