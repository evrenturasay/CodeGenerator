using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CodeGenApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "project",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    createdat = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_project", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "entity_definition",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    projectid = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_entity_definition", x => x.id);
                    table.ForeignKey(
                        name: "fk_entity_definition_project_projectid",
                        column: x => x.projectid,
                        principalTable: "project",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "property_definition",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    entitydefinitionid = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    datatype = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    isrequired = table.Column<bool>(type: "boolean", nullable: false),
                    maxlength = table.Column<int>(type: "integer", nullable: true),
                    isunique = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_property_definition", x => x.id);
                    table.ForeignKey(
                        name: "fk_property_definition_entity_definition_entitydefinitionid",
                        column: x => x.entitydefinitionid,
                        principalTable: "entity_definition",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "relation_definition",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    projectid = table.Column<int>(type: "integer", nullable: false),
                    principalentityid = table.Column<int>(type: "integer", nullable: false),
                    dependententityid = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_relation_definition", x => x.id);
                    table.ForeignKey(
                        name: "fk_relation_definition_entity_definition_dependententityid",
                        column: x => x.dependententityid,
                        principalTable: "entity_definition",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_relation_definition_entity_definition_principalentityid",
                        column: x => x.principalentityid,
                        principalTable: "entity_definition",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_relation_definition_project_projectid",
                        column: x => x.projectid,
                        principalTable: "project",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_entity_definition_projectid_name",
                table: "entity_definition",
                columns: new[] { "projectid", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_project_name",
                table: "project",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_property_definition_entitydefinitionid_name",
                table: "property_definition",
                columns: new[] { "entitydefinitionid", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_relation_definition_dependententityid",
                table: "relation_definition",
                column: "dependententityid");

            migrationBuilder.CreateIndex(
                name: "ix_relation_definition_principalentityid_dependententityid",
                table: "relation_definition",
                columns: new[] { "principalentityid", "dependententityid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_relation_definition_projectid",
                table: "relation_definition",
                column: "projectid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "property_definition");

            migrationBuilder.DropTable(
                name: "relation_definition");

            migrationBuilder.DropTable(
                name: "entity_definition");

            migrationBuilder.DropTable(
                name: "project");
        }
    }
}
