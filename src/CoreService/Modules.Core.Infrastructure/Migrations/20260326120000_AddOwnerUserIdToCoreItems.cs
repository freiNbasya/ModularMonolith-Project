using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Core.Infrastructure.Migrations
{
    public partial class AddOwnerUserIdToCoreItems : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_core_items_normalized_title",
                table: "core_items");

            migrationBuilder.AddColumn<Guid>(
                name: "OwnerUserId",
                table: "core_items",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.CreateIndex(
                name: "ix_core_items_owner_normalized_title",
                table: "core_items",
                columns: new[] { "OwnerUserId", "NormalizedTitle" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_core_items_owner_normalized_title",
                table: "core_items");

            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                table: "core_items");

            migrationBuilder.CreateIndex(
                name: "ix_core_items_normalized_title",
                table: "core_items",
                column: "NormalizedTitle");
        }
    }
}
