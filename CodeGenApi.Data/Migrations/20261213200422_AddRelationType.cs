using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeGenApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRelationType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "relationtype",
                table: "relation_definition",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                // Bu sürümden önce yalnızca bire-çok ilişki vardı; mevcut kayıtlar bu tipte kalır.
                defaultValue: "OneToMany");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "relationtype",
                table: "relation_definition");
        }
    }
}
