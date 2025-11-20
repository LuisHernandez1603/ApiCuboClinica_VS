using System;

namespace ApiCubo.DTO
{
    public class FactCitaDTO
    {
        public int IdHecho { get; set; }

        // Datos del paciente
        public int IdPaciente { get; set; }
        public string NombrePaciente { get; set; }
        public string ApellidoPaciente { get; set; }
        public string CedulaPaciente { get; set; }
        public string TelefonoPaciente { get; set; }
        public string CorreoPaciente { get; set; }
        public DateTime FechaNacimiento { get; set; }

        // Datos del doctor
        public int IdDoctor { get; set; }
        public string NombreDoctor { get; set; }
        public string ApellidoDoctor { get; set; }
        public string TelefonoDoctor { get; set; }
        public string CorreoDoctor { get; set; }
        public string Especialidad { get; set; }

        // Datos del recepcionista
        public int IdRecepcionista { get; set; }
        public string NombreRecepcionista { get; set; }
        public string ApellidoRecepcionista { get; set; }
        public string TelefonoRecepcionista { get; set; }
        public string CorreoRecepcionista { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string CodigoRecepcionista { get; set; }

        // Datos de la cita
        public int IdCita { get; set; }
        public string CodigoCita { get; set; }
        public string Confirmacion { get; set; }  // Confirmada, Pendiente, Cancelada
        public DateTime FechaCita { get; set; }

        // Datos del tiempo
        public int IdTiempo { get; set; }
        public int Dia { get; set; }
        public int Mes { get; set; }
        public int Año { get; set; }
        public int Trimestre { get; set; }
    }
}
