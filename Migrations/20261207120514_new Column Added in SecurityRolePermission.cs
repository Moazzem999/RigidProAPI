using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RigidProAPI.Migrations
{
    /// <inheritdoc />
    public partial class newColumnAddedinSecurityRolePermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsApproval",
                table: "SecurityRolePermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproval",
                table: "SecurityRolePermissions");
        }
    }
}
