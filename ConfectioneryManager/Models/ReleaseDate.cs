using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConfectioneryManager.Models
{
    public class ReleaseDate
    {
        public long id_release { get; set; }  
        public DateTime date_realease { get; set; }

        public List<ReleaseLine> ReleaseLines { get; set; }
    }
}