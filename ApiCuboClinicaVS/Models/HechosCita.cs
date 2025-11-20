using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiCubo.Models
{
    [Table("HechosCita")]
    public class HechosCita
    {
        [Key]
        [Column("IdHecho")]
        public int IdHecho { get; set; }

        [Column("DimPacienteId")]
        public int DimPacienteId { get; set; }

        [Column("DimRecepcionistaId")]
        public int DimRecepcionistaId { get; set; }

        [Column("DimTiempoId")]
        public int DimTiempoId { get; set; }

        [Column("DimCitasId")]
        public int DimCitasId { get; set; }

        [Column("DimDoctorId")]
        public int DimDoctorId { get; set; }

        // Relaciones de navegación
        [ForeignKey("DimPacienteId")]
        public virtual DimPaciente DimPaciente { get; set; }

        [ForeignKey("DimRecepcionistaId")]
        public virtual DimRecepcionista DimRecepcionista { get; set; }

        [ForeignKey("DimTiempoId")]
        public virtual DimTiempo DimTiempo { get; set; }

        [ForeignKey("DimCitasId")]
        public virtual DimCita DimCitas { get; set; }

        [ForeignKey("DimDoctorId")]
        public virtual DimDoctor DimDoctor { get; set; }
    }
}
