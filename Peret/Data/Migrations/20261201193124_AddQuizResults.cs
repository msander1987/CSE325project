using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Peret.Migrations;

/// <inheritdoc />
public partial class _20261201193124_AddQuizResults : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "QuizResults",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<string>(type: "TEXT", nullable: true),
                PlayerName = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                Mode = table.Column<int>(type: "INTEGER", nullable: false),
                IsGroupGame = table.Column<bool>(type: "INTEGER", nullable: false),
                TotalScore = table.Column<int>(type: "INTEGER", nullable: false),
                QuestionsPlayed = table.Column<int>(type: "INTEGER", nullable: false),
                PlayedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_QuizResults", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "QuizResults");
    }
}
