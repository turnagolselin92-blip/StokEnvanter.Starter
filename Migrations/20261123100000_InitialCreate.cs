using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using StokEnvanter.Starter.Data;

#nullable disable

namespace StokEnvanter.Starter.Migrations;

[DbContext(typeof(InventoryDbContext))]
[Migration("20261123100000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Categories", x => x.Id));

        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Code = table.Column<string>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Price = table.Column<decimal>(type: "TEXT", nullable: false),
                StockQuantity = table.Column<int>(type: "INTEGER", nullable: false),
                CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.Id);
                table.ForeignKey(
                    name: "FK_Products_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Products_CategoryId",
            table: "Products",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Products_Code",
            table: "Products",
            column: "Code",
            unique: true);

        migrationBuilder.InsertData(
            table: "Categories",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "Elektronik" },
                { 2, "Kırtasiye" },
                { 3, "Temizlik" }
            });

        migrationBuilder.InsertData(
            table: "Products",
            columns: new[] { "Id", "CategoryId", "Code", "Description", "Name", "Price", "StockQuantity" },
            values: new object[,]
            {
                { 1, 1, "URN-001", "1 metre bağlantı kablosu", "USB-C Kablo", 149.90m, 20 },
                { 2, 1, "URN-002", "Kablolu klavye", "Klavye", 499.00m, 8 },
                { 3, 2, "URN-003", "A5 çizgili defter", "Defter", 69.50m, 35 },
                { 4, 2, "URN-004", "Mavi mürekkepli", "Tükenmez Kalem", 19.90m, 75 },
                { 5, 3, "URN-005", "500 ml", "Sıvı Sabun", 89.90m, 12 },
                { 6, 3, "URN-006", "2'li paket", "Kağıt Havlu", 54.00m, 24 }
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Products");
        migrationBuilder.DropTable(name: "Categories");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        InventorySnapshotDefinition.Build(modelBuilder);
    }
}
