using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Travel_booking_site.DAL.Migrations
{
    /// <inheritdoc />
    public partial class FixWishlistEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Wishlists_UserId",
                table: "Wishlists");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Wishlists");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "Wishlists");

            migrationBuilder.DropColumn(
                name: "DeletedOn",
                table: "Wishlists");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Wishlists");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Wishlists");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Wishlists");

            migrationBuilder.CreateIndex(
                name: "IX_Wishlists_UserId_RoomId",
                table: "Wishlists",
                columns: new[] { "UserId", "RoomId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Wishlists_UserId_RoomId",
                table: "Wishlists");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Wishlists",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "Wishlists",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedOn",
                table: "Wishlists",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Wishlists",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Wishlists",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Wishlists",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wishlists_UserId",
                table: "Wishlists",
                column: "UserId");
        }
    }
}
