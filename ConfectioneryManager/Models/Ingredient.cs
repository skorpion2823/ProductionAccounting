using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConfectioneryManager.Models
{
    [Table("ingredients_reference")]
    public class Ingredient
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_ingredient")]
        public long id_ingredient { get; set; }

        [Column("ingredient")]
        [Required]
        [MaxLength(64)]
        public string ingredient { get; set; }

        [Column("price")]
        [Required]
        public decimal price { get; set; }

        // Навигационное свойство для рецептов
        public virtual ICollection<Recipe> Recipes { get; set; }
    }
}