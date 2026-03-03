using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entities
{
    public class Order
    {
        public int ID { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
    }

    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Order");

            builder.HasKey(o => o.ID);

            builder.Property(o => o.ID)
                   .IsRequired()
                   .ValueGeneratedOnAdd();

            builder.Property(o => o.ItemName)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.Property(o => o.Quantity)
                   .IsRequired();
        }
    }
}
