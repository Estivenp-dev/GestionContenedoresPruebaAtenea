using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SeguimientoContenedores.Domain.Entidades;

namespace SeguiminetoContenedores.Infrastructure.Persistencia.Configuraciones
{
    // Configuración de la entidad SubProcesosContenedor
    public class ConfiguracionSubProcesosContenedores : IEntityTypeConfiguration<SubProcesosContenedor>
    {
        // Método para configurar la entidad
        public void Configure(EntityTypeBuilder<SubProcesosContenedor> builder)
        {
            //pripiedades de la entidad subprocesos contenedor
            builder.ToTable("SubProcesosContenedor");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nombre)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(x => x.CreadoEn)
                   .IsRequired();

            builder.Property(x => x.Paso)
                   .IsRequired();

            builder.Property(x => x.RutaArchivo)
                   .HasMaxLength(300);

            builder.HasOne(x => x.Contenedor)
                   .WithMany()
                   .HasForeignKey(x => x.ContainerId)
                   .OnDelete(DeleteBehavior.Cascade);
        }

    }
}
