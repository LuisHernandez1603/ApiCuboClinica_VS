using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiCubo.Models
{
    [Table("DimDoctor")]
    public class DimDoctor
    {
        [Key]
        [Column("IdDimDoctor")]
        public int IdDimDoctor { get; set; }

        [Column("IdDoctor")]
        public string IdDoctor { get; set; }

        [Column("Nombre")]
        public string Nombre { get; set; }

        [Column("Apellido")]
        public string Apellido { get; set; }

        [Column("Telefono")]
        public string Telefono { get; set; }

        [Column("Correo")]
        public string Correo { get; set; }

        [Column("DescripcionEspecialidad")]
        public string DescripcionEspecialidad { get; set; }

        public virtual ICollection<HechosCita> HechosCitas { get; set; }
    }
}
