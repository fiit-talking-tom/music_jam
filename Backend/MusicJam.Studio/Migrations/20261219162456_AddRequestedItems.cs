using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusicJam.Studio.Migrations
{
    /// <inheritdoc />
    public partial class AddRequestedItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "requested_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_requested_items", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_requested_items_user_id",
                table: "requested_items",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "requested_items");
        }
    }
}
