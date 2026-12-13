using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusicJam.Studio.Migrations
{
    /// <inheritdoc />
    public partial class Agreements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "agreements",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<int>(type: "integer", nullable: false),
                    content = table.Column<string>(type: "text", nullable: false),
                    hash = table.Column<long>(type: "bigint", nullable: false),
                    published_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_agreements", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_agreement_acceptances",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    agreement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accepted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    revoked_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_agreement_acceptances", x => x.id);
                    table.ForeignKey(
                        name: "fk_user_agreement_acceptances_agreements_agreement_id",
                        column: x => x.agreement_id,
                        principalTable: "agreements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_agreements_type_hash",
                table: "agreements",
                columns: new[] { "type", "hash" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_agreements_type_is_active",
                table: "agreements",
                columns: new[] { "type", "is_active" });

            migrationBuilder.CreateIndex(
                name: "ix_user_agreement_acceptances_agreement_id",
                table: "user_agreement_acceptances",
                column: "agreement_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_agreement_acceptances_user_id_agreement_id",
                table: "user_agreement_acceptances",
                columns: new[] { "user_id", "agreement_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "user_agreement_acceptances");

            migrationBuilder.DropTable(
                name: "agreements");
        }
    }
}
