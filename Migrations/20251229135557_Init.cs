using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using PocDotnet10.Models;

#nullable disable

namespace PocDotnet10.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Windows = table.Column<ImmutableHashSet<string>>(type: "jsonb", nullable: false),
                    Wheels = table.Column<ImmutableHashSet<Wheel>>(type: "jsonb", nullable: false),
                    Doors = table.Column<ImmutableList<Door>>(type: "jsonb", nullable: false),
                    Stickers = table.Column<ImmutableList<string>>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cars");
        }
    }
}
