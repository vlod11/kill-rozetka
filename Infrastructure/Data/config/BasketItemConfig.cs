using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.config
{
    public class BasketItemConfig : IEntityTypeConfiguration<BasketItem>
    {
        public void Configure(EntityTypeBuilder<BasketItem> builder)
        {
            builder.Property(p => p.Id).IsRequired();
            builder.Property(p => p.Code).IsRequired().HasMaxLength(185);
            builder.Property(p => p.ProductName).IsRequired().HasMaxLength(120);
            //TODO: SQLite doesn't have support for decimal.
            builder.Property(p => p.Price).HasColumnType("decimal(20,2)");
            builder.Property(p => p.Quantity).IsRequired();
            builder.Property(p => p.PictureUrl).IsRequired();
            builder.Property(p => p.Brand).IsRequired();
            builder.Property(p => p.Type).IsRequired();
        }
    }
}