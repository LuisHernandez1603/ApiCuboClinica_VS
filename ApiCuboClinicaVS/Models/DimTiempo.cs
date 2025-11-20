using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiCubo.Models
{
    [Table("DimTiempo")]
    public class DimTiempo
    {
        [Key]
        [Column("IdDimTiempo")]
        public int IdDimTiempo { get; set; }

        [Column("Fecha")]
        public DateTime Fecha { get; set; }

        [Column("Dia")]
        public int Dia { get; set; }

        [Column("Mes")]
        public int Mes { get; set; }

        [Column("Año")]
        public int Año { get; set; }

        [Column("Trimestre")]
        public int Trimestre { get; set; }

        public virtual ICollection<HechosCita> HechosCitas { get; set; }
    }
}
