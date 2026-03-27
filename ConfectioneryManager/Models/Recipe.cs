using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfectioneryManager.Models
{
    public class Recipe
    {
        public long id_product { get; set; }
        public long id_ingredient { get; set; }  
        public long number { get; set; }
        public long quantity { get; set; }

        public Product Product { get; set; }
        public Ingredient Ingredient { get; set; }
    }

}
