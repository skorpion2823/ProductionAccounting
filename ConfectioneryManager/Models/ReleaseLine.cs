// Models/ReleaseLine.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConfectioneryManager.Models
{
    [Table("release_lines")]
    public class ReleaseLine
    {
        // Составной ключ
        [Key, Column(Order = 0)]
        public long id_release { get; set; }

        [Key, Column(Order = 1)]
        public long id_product { get; set; }

        [Required]
        [Column("number")]
        public long number { get; set; }

        [Required]
        [Column("quantity")]
        public long quantity { get; set; }

        // НАВИГАЦИОННЫЕ СВОЙСТВА - УБИРАЕМ или исправляем
        // public virtual ReleaseDate ReleaseDate { get; set; }
        // public virtual Product Product { get; set; }
    }
}