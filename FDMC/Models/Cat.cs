using System.ComponentModel.DataAnnotations;

namespace FDMC.Models
{
    public class Cat
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public int Age { get; set; }

        [Required]
        public string? Breed { get; set; }

        public string? ImageURL { get; set; }


    }
}
