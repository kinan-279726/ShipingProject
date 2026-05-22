using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class editUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateIndex(
                name: "IX_TbUserSubscriptions_UserId",
                table: "TbUserSubscriptions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TbUsersSender_UserId",
                table: "TbUsersSender",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TbUsersReceivers_UserId",
                table: "TbUsersReceivers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TbCarriers_UserId",
                table: "TbCarriers",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
        }
    }
}
