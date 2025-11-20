using System;
using System.Linq;
using System.Web.Http;
using System.Data.Entity;
using ApiCubo.Models;

namespace ApiCubo.Controllers
{
    [RoutePrefix("api/HechosCita")]
    public class HechosCitaController : ApiController
    {
        private DWContext db = new DWContext();

        // =====================================
        // 1️⃣ Total de citas por mes
        // GET: api/HechosCita/PorMes
        // =====================================
        [HttpGet]
        [Route("PorMes")]
        public IHttpActionResult GetTotalCitasPorMes()
        {
            try
            {
                var result = db.HechosCita
                    .Include(h => h.DimTiempo)
                    .GroupBy(h => h.DimTiempo.Mes)
                    .Select(g => new { Mes = g.Key, TotalCitas = g.Count() })
                    .OrderBy(x => x.Mes)
                    .ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(new Exception("Error real: " + ex.Message));
            }
        }

        // =====================================
        // 2️⃣ Total de citas por trimestre
        // GET: api/HechosCita/PorTrimestre
        // =====================================
        [HttpGet]
        [Route("PorTrimestre")]
        public IHttpActionResult GetTotalCitasPorTrimestre()
        {
            var total = db.HechosCita
                .Include(h => h.DimTiempo)
                .GroupBy(h => h.DimTiempo.Trimestre)
                .Select(g => new
                {
                    Trimestre = g.Key,
                    TotalCitas = g.Count()
                })
                .OrderBy(x => x.Trimestre)
                .ToList();

            return Ok(total);
        }

        // =====================================
        // 3️⃣ Total de citas por año
        // GET: api/HechosCita/PorAno
        // =====================================
        [HttpGet]
        [Route("PorAno")]
        public IHttpActionResult GetTotalCitasPorAno()
        {
            var total = db.HechosCita
                .Include(h => h.DimTiempo)
                .GroupBy(h => h.DimTiempo.Año)
                .Select(g => new
                {
                    Año = g.Key,
                    TotalCitas = g.Count()
                })
                .OrderBy(x => x.Año)
                .ToList();

            return Ok(total);
        }

        // =====================================
        // 4️⃣ Total de citas por doctor
        // GET: api/HechosCita/PorDoctor
        // =====================================
        [HttpGet]
        [Route("PorDoctor")]
        public IHttpActionResult GetTotalCitasPorDoctor()
        {
            var total = db.HechosCita
                .Include(h => h.DimDoctor)
                .GroupBy(h => new { h.DimDoctor.Nombre, h.DimDoctor.Apellido })
                .Select(g => new
                {
                    Doctor = g.Key.Nombre + " " + g.Key.Apellido,
                    TotalCitas = g.Count()
                })
                .OrderByDescending(x => x.TotalCitas)
                .ToList();

            return Ok(total);
        }

        // =====================================
        // 5️⃣ Total de citas por paciente
        // GET: api/HechosCita/PorPaciente
        // =====================================
        [HttpGet]
        [Route("PorPaciente")]
        public IHttpActionResult GetTotalCitasPorPaciente()
        {
            var total = db.HechosCita
                .Include(h => h.DimPaciente)
                .GroupBy(h => new { h.DimPaciente.Nombre, h.DimPaciente.Apellido })
                .Select(g => new
                {
                    Paciente = g.Key.Nombre + " " + g.Key.Apellido,
                    TotalCitas = g.Count()
                })
                .OrderByDescending(x => x.TotalCitas)
                .ToList();

            return Ok(total);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
