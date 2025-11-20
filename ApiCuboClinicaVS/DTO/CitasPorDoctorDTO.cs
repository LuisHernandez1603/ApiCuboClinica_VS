namespace ApiCubo.DTO
{
    public class CitasPorDoctorDTO
    {
        public string NombreDoctor { get; set; }     // Nombre completo del doctor
        public string Especialidad { get; set; }     // Descripción de la especialidad
        public int TotalCitas { get; set; }          // Total de citas atendidas
    }
}
