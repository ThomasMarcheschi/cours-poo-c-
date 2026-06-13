using System.ComponentModel.DataAnnotations;

namespace ASPNET.Models.ViewModels
{

    public class CarCreateVM
    {

        [Required(ErrorMessage = "Marque requise")]
        [StringLength(50)]
        public string Brand { get; set; }

        [Required]
        [StringLength(50)]
        public string Model { get; set; }

        [Range(1, 15, ErrorMessage = "Chiffre entre 1 et 15")]
        public int NbSeats { get; set; }
    }
}