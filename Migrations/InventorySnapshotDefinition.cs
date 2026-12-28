using Microsoft.EntityFrameworkCore;

#pragma warning disable 612, 618

namespace StokEnvanter.Starter.Migrations;

// Başlangıç migration'ı ve model snapshot için ortak EF Core şema tanımı.
// Sonraki migration'lar dotnet ef aracılığıyla normal şekilde üretilebilir.
internal static class InventorySnapshotDefinition
{
    internal static void Build(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        modelBuilder.Entity("StokEnvanter.Starter.Models.Category", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);
            b.Property<string>("Name")
                .IsRequired()
                .HasColumnType("TEXT");
            b.HasKey("Id");
            b.ToTable("Categories");
            b.HasData(
                new { Id = 1, Name = "Elektronik" },
                new { Id = 2, Name = "Kırtasiye" },
                new { Id = 3, Name = "Temizlik" });
        });

        modelBuilder.Entity("StokEnvanter.Starter.Models.Product", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);
            b.Property<int>("CategoryId").HasColumnType("INTEGER");
            b.Property<string>("Code").IsRequired().HasColumnType("TEXT");
            b.Property<string>("Description").HasColumnType("TEXT");
            b.Property<string>("Name").IsRequired().HasColumnType("TEXT");
            b.Property<decimal>("Price").HasColumnType("TEXT");
            b.Property<int>("StockQuantity").HasColumnType("INTEGER");
            b.HasKey("Id");
            b.HasIndex("CategoryId");
            b.HasIndex("Code").IsUnique();
            b.ToTable("Products");
            b.HasData(
                new { Id = 1, CategoryId = 1, Code = "URN-001", Description = "1 metre bağlantı kablosu", Name = "USB-C Kablo", Price = 149.90m, StockQuantity = 20 },
                new { Id = 2, CategoryId = 1, Code = "URN-002", Description = "Kablolu klavye", Name = "Klavye", Price = 499.00m, StockQuantity = 8 },
                new { Id = 3, CategoryId = 2, Code = "URN-003", Description = "A5 çizgili defter", Name = "Defter", Price = 69.50m, StockQuantity = 35 },
                new { Id = 4, CategoryId = 2, Code = "URN-004", Description = "Mavi mürekkepli", Name = "Tükenmez Kalem", Price = 19.90m, StockQuantity = 75 },
                new { Id = 5, CategoryId = 3, Code = "URN-005", Description = "500 ml", Name = "Sıvı Sabun", Price = 89.90m, StockQuantity = 12 },
                new { Id = 6, CategoryId = 3, Code = "URN-006", Description = "2'li paket", Name = "Kağıt Havlu", Price = 54.00m, StockQuantity = 24 });
        });

        modelBuilder.Entity("StokEnvanter.Starter.Models.Product", b =>
        {
            b.HasOne("StokEnvanter.Starter.Models.Category", "Category")
                .WithMany("Products")
                .HasForeignKey("CategoryId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            b.Navigation("Category");
        });

        modelBuilder.Entity("StokEnvanter.Starter.Models.Category", b =>
        {
            b.Navigation("Products");
        });
    }
}
