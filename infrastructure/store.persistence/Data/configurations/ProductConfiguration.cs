using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace store.persistence.Data.configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Name).IsRequired().HasColumnType("varchar").HasMaxLength(256);
            builder.Property(p => p.Description).IsRequired().HasColumnType("varchar").HasMaxLength(512);
            builder.Property(p => p.PictureUrl).IsRequired().HasColumnType("varchar").HasMaxLength(256);
            builder.Property(p => p.Price).HasColumnType("decimal(18,2)");

            //relation between product and brand
            builder.HasOne(p => p.Brand)
                   .WithMany()
                   .HasForeignKey(p => p.BrandId)
                   .OnDelete(DeleteBehavior.NoAction);

            //relation between product and type
            builder.HasOne(p => p.Type)
                   .WithMany()
                   .HasForeignKey(p => p.TypeId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
