using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentAttendanceManager.Migrations;

/// <inheritdoc />
public partial class AttendanceDateTimeUniqueIndex : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Attendances_StudentId",
            table: "Attendances");

        migrationBuilder.AlterColumn<DateTime>(
            name: "Date",
            table: "Attendances",
            type: "TEXT",
            nullable: false,
            oldClrType: typeof(DateOnly),
            oldType: "TEXT");

        migrationBuilder.CreateIndex(
            name: "IX_Attendances_StudentId_Date",
            table: "Attendances",
            columns: new[] { "StudentId", "Date" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Attendances_StudentId_Date",
            table: "Attendances");

        migrationBuilder.AlterColumn<DateOnly>(
            name: "Date",
            table: "Attendances",
            type: "TEXT",
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "TEXT");

        migrationBuilder.CreateIndex(
            name: "IX_Attendances_StudentId",
            table: "Attendances",
            column: "StudentId");
    }
}
