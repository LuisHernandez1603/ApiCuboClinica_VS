using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiCubo.Models
{
    [Table("DimCitas")]
    public class DimCita
    {
        [Key]
        [Column("IdDimCitas")]
        public int IdDimCitas { get; set; }

        [Column("IdCitas")]
        public string IdCitas { get; set; }

        [Column("Confirmacion")]
        public string Confirmacion { get; set; }

        [Column("Fecha")]
        public DateTime Fecha { get; set; }

        [Column("CodigoCita")]
        public string CodigoCita { get; set; }

        public virtual ICollection<HechosCita> HechosCitas { get; set; }
    }
}
