using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StripeWebApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PriceId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ImageUrl", "Name", "PriceId" },
                values: new object[,]
                {
                    { 1, "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=400", "T-Shirt", "price_1TKcVDDlyb8LCbKlDLRKEh3A" },
                    { 2, "https://images.unsplash.com/photo-1556821840-3a63f95609a7?w=400", "Hoodie", "price_1TKcVDDlyb8LCbKlDLRKEh3A" },
                    { 3, "https://images.unsplash.com/photo-1588850561407-ed78c334e67a?w=400", "Cap", "price_1TKcVDDlyb8LCbKlDLRKEh3A" },
                    { 4, "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400", "Sneakers", "price_1TKcVDDlyb8LCbKlDLRKEh3A" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Items");
        }
    }
}
