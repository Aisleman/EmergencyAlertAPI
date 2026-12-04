using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmergencyAlertAPI.Migrations
{
    /// <inheritdoc />
    public partial class SyncAlertConfigurationModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DefaultSeverity",
                table: "AlertConfigurations",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultSeverity",
                table: "AlertConfigurations");
        }
    }
}
