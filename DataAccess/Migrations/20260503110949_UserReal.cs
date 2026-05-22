using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UserReal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TbUserSubscriptions_UserId",
                table: "TbUserSubscriptions",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbUsersSender_UserId",
                table: "TbUsersSender",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbUsersReceivers_UserId",
                table: "TbUsersReceivers",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbCarriers_UserId",
                table: "TbCarriers",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TbCarriers_AspNetUsers_UserId",
                table: "TbCarriers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TbUsersReceivers_AspNetUsers_UserId",
                table: "TbUsersReceivers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TbUsersSender_AspNetUsers_UserId",
                table: "TbUsersSender",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TbUserSubscriptions_AspNetUsers_UserId",
                table: "TbUserSubscriptions",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbCarriers_AspNetUsers_UserId",
                table: "TbCarriers");

            migrationBuilder.DropForeignKey(
                name: "FK_TbUsersReceivers_AspNetUsers_UserId",
                table: "TbUsersReceivers");

            migrationBuilder.DropForeignKey(
                name: "FK_TbUsersSender_AspNetUsers_UserId",
                table: "TbUsersSender");

            migrationBuilder.DropForeignKey(
                name: "FK_TbUserSubscriptions_AspNetUsers_UserId",
                table: "TbUserSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_TbUserSubscriptions_UserId",
                table: "TbUserSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_TbUsersSender_UserId",
                table: "TbUsersSender");

            migrationBuilder.DropIndex(
                name: "IX_TbUsersReceivers_UserId",
                table: "TbUsersReceivers");

            migrationBuilder.DropIndex(
                name: "IX_TbCarriers_UserId",
                table: "TbCarriers");
        }
    }
}
