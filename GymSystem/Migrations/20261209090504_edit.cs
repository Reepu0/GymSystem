using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymSystem.Migrations
{
    /// <inheritdoc />
    public partial class edit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Memeberships_Members_MemberId",
                table: "Memeberships");

            migrationBuilder.DropForeignKey(
                name: "FK_Memeberships_Plans_PlanId",
                table: "Memeberships");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Memeberships",
                table: "Memeberships");

            migrationBuilder.RenameTable(
                name: "Memeberships",
                newName: "Memberships");

            migrationBuilder.RenameIndex(
                name: "IX_Memeberships_PlanId",
                table: "Memberships",
                newName: "IX_Memberships_PlanId");

            migrationBuilder.RenameIndex(
                name: "IX_Memeberships_MemberId",
                table: "Memberships",
                newName: "IX_Memberships_MemberId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Memberships",
                table: "Memberships",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Memberships_Members_MemberId",
                table: "Memberships",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Memberships_Plans_PlanId",
                table: "Memberships",
                column: "PlanId",
                principalTable: "Plans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Memberships_Members_MemberId",
                table: "Memberships");

            migrationBuilder.DropForeignKey(
                name: "FK_Memberships_Plans_PlanId",
                table: "Memberships");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Memberships",
                table: "Memberships");

            migrationBuilder.RenameTable(
                name: "Memberships",
                newName: "Memeberships");

            migrationBuilder.RenameIndex(
                name: "IX_Memberships_PlanId",
                table: "Memeberships",
                newName: "IX_Memeberships_PlanId");

            migrationBuilder.RenameIndex(
                name: "IX_Memberships_MemberId",
                table: "Memeberships",
                newName: "IX_Memeberships_MemberId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Memeberships",
                table: "Memeberships",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Memeberships_Members_MemberId",
                table: "Memeberships",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Memeberships_Plans_PlanId",
                table: "Memeberships",
                column: "PlanId",
                principalTable: "Plans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
