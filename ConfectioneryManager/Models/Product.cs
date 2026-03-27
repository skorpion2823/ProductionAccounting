using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConfectioneryManager.Models
{
    [Table("products_reference")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_product")]
        public long id_product { get; set; }

        [Column("product")]
        [Required]
        [MaxLength(64)]
        public string product { get; set; }

        [Column("price")]
        [Required]
        public decimal price { get; set; }

        // Навигационное свойство для рецептов
        public virtual ICollection<Recipe> Recipes { get; set; }
    }
}