using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _31241024413_NguyenPhuongVy.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ShippingDetailId",
                table: "HoaDons",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "HoaDons",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HoaDons_ShippingDetailId",
                table: "HoaDons",
                column: "ShippingDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDons_UserId",
                table: "HoaDons",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_HoaDons_ShippingDetails_ShippingDetailId",
                table: "HoaDons",
                column: "ShippingDetailId",
                principalTable: "ShippingDetails",
                principalColumn: "ID",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HoaDons_ShippingDetails_ShippingDetailId",
                table: "HoaDons");

            migrationBuilder.DropIndex(
                name: "IX_HoaDons_ShippingDetailId",
                table: "HoaDons");

            migrationBuilder.DropIndex(
                name: "IX_HoaDons_UserId",
                table: "HoaDons");

            migrationBuilder.DropColumn(
                name: "ShippingDetailId",
                table: "HoaDons");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "HoaDons");
        }
    }
}
