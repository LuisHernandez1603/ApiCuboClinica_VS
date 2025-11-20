using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiCubo.Models
{
    [Table("DimRecepcionista")]
    public class DimRecepcionista
    {
        [Key]
        [Column("IdDimRecepcionista")]
        public int IdDimRecepcionista { get; set; }

        [Column("IdRecepcionista")]
        public string IdRecepcionista { get; set; }

        [Column("Nombre")]
        public string Nombre { get; set; }

        [Column("Apellido")]
        public string Apellido { get; set; }

        [Column("Telefono")]
        public string Telefono { get; set; }

        [Column("Correo")]
        public string Correo { get; set; }

        [Column("FechaIngreso")]
        public DateTime? FechaIngreso { get; set; }

        [Column("CodigoRecepcionista")]
        public string CodigoRecepcionista { get; set; }

        public virtual ICollection<HechosCita> HechosCitas { get; set; }
    }
}
