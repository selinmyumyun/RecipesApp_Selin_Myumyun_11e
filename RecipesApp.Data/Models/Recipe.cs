using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipesApp.Data.Models
{

    public class Recipe
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)] 
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(100)]
        public string Comments { get; set; }

        public int? CategoryId { get; set; }
        public Category Category { get; set; }

        public List<User> Users { get; set; } = new List<User>();
    }
}
