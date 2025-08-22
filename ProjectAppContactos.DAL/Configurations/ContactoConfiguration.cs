using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectAppContactos.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAppContactos.DAL.Configurations
{
    public class ContactoConfiguration : IEntityTypeConfiguration<Contacto>
    {
        public void Configure(EntityTypeBuilder<Contacto> builder)
        {
            //Nombre de tabla y esquema
            builder.ToTable("Contactos", "public");
            //Declarar la clave primaria de la tabla
            builder.HasKey(c => c.Id);
            //Configurar todas las propiedades
            builder.Property(c => c.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");   //generar UUID automaticamente
            builder.Property(c => c.Nombre)
                .HasColumnName("nombre")
                .HasMaxLength(100)
                .IsRequired(true);
            builder.Property(c => c.Telefono)
                .HasColumnName("telefono")
                .HasMaxLength(8)
                .IsRequired(true);
            builder.Property(c => c.FechaNacimiento)
                .HasColumnName("fecha_nacimiento")
                .HasColumnType("date")
                .IsRequired(false);
            builder.Property(c => c.FechaRegistro)
                .HasColumnName("fecha_registro")
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")       //fecha de registro automaticamente
                .IsRequired(true);
        }
    }
}
