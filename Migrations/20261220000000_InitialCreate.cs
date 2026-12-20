using MenaxhimiBibliotekes.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MenaxhimiBibliotekes.Migrations;

[DbContext(typeof(LibraryDbContext))]
[Migration("20261220000000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Books",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Author = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Category = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                PublicationYear = table.Column<int>(type: "INTEGER", nullable: false),
                ISBN = table.Column<string>(type: "TEXT", nullable: false),
                IsAvailable = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Books", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Books_ISBN",
            table: "Books",
            column: "ISBN",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Books");
    }
}
