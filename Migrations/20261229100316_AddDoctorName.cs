using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalQueueSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddDoctorName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DoctorName",
                table: "QueueTickets",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DoctorName",
                table: "QueueTickets");
        }
    }
}
