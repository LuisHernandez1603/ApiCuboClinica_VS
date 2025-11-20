namespace ApiCubo.DTO
{
    public class CitasMensualesDTO
    {
        public string Mes { get; set; }       // Nombre del mes (Enero, Febrero, ...)
        public int TotalCitas { get; set; }   // Total de citas en ese mes
    }
}
