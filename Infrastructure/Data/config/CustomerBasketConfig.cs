using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.config
{
    public class CustomerBasketConfig : IEntityTypeConfiguration<CustomerBasket>
    {
        public void Configure(EntityTypeBuilder<CustomerBasket> builder)
        {
            builder.Property(p => p.Id).IsRequired();
            //TODO: SQLite doesn't have support for decimal.
            builder.Property(p => p.ShippingPrice).HasColumnType("decimal(20,2)");
        }
    }
}