using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DontForget.Api.Migrations;

/// <inheritdoc />
public partial class _20261202094607_NoteContentAndType : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Content",
            table: "Notes",
            type: "TEXT",
            maxLength: 10000,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "TEXT",
            oldNullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Type",
            table: "Notes",
            type: "TEXT",
            maxLength: 20,
            nullable: false,
            defaultValue: "Text");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Type",
            table: "Notes");

        migrationBuilder.AlterColumn<string>(
            name: "Content",
            table: "Notes",
            type: "TEXT",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "TEXT",
            oldMaxLength: 10000);
    }
}
