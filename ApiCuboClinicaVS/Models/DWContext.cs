using System;
using System.Data.Entity;

namespace ApiCubo.Models
{
    public class DWContext : DbContext
    {
        public DWContext() : base("name=DWContext")
        {
            this.Configuration.LazyLoadingEnabled = false;
            this.Configuration.ProxyCreationEnabled = false;
        }

        public DbSet<DimPaciente> DimPaciente { get; set; }
        public DbSet<DimDoctor> DimDoctor { get; set; }
        public DbSet<DimRecepcionista> DimRecepcionista { get; set; }
        public DbSet<DimCita> DimCita { get; set; }
        public DbSet<DimTiempo> DimTiempo { get; set; }

        // CORREGIDO
        public DbSet<HechosCita> HechosCita { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder
                .Conventions
                .Remove<System.Data.Entity.ModelConfiguration.Conventions
                .PluralizingEntitySetNameConvention>();

            base.OnModelCreating(modelBuilder);
        }
    }
}
