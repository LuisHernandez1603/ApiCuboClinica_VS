using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiCubo.Models
{
    [Table("DimPaciente")]
    public class DimPaciente
    {
        [Key]
        [Column("IdPacientes")]
        public int IdPacientes { get; set; }

        [Column("IdPaciente")]
        public string IdPaciente { get; set; }

        [Column("Cedula")]
        public string Cedula { get; set; }

        [Column("Telefono")]
        public string Telefono { get; set; }

        [Column("Nombre")]
        public string Nombre { get; set; }

        [Column("Apellido")]
        public string Apellido { get; set; }

        [Column("Correo")]
        public string Correo { get; set; }

        [Column("FechaDeNacimiento")]
        public DateTime? FechaDeNacimiento { get; set; }

        // CORREGIDO
        public virtual ICollection<HechosCita> HechosCitas { get; set; }
    }
}
