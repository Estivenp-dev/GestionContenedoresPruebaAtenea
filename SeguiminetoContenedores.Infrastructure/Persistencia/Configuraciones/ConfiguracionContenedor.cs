using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SeguimientoContenedores.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeguiminetoContenedores.Infrastructure.Persistencia.Configuraciones
{
    // Configuración de la entidad Contenedor
    public class ConfiguracionContenedor: IEntityTypeConfiguration<Contenedor>
    {
  
        public void Configure(EntityTypeBuilder<Contenedor> builder)
        {
            // Configurar la tabla y las propiedades
            builder.ToTable("Containers");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.NumeroContenedor)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(x => x.PasoActual)
                   .IsRequired();

            builder.Property(x => x.Estado)
                   .IsRequired();

            builder.Property(x => x.CreadoEn)
                   .IsRequired();

            builder.Property(x => x.EditadoEn)
                   .IsRequired();
        }

    }
}
