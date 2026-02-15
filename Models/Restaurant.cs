using System.ComponentModel.DataAnnotations;

namespace RestaurantReviewApp.Models
{
    public class Restaurant
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Location { get; set; }

        public string CuisineType { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        public string Reviews { get; set; }
    }
}
