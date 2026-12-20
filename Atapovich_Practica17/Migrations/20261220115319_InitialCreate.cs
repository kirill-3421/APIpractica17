using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Atapovich_Practica17.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RegisteredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Quizzes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TimeLimitSeconds = table.Column<int>(type: "int", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AuthorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quizzes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Quizzes_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    QuizId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questions_Quizzes_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quizzes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AnswerOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false),
                    QuestionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnswerOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnswerOptions_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "FullName", "RegisteredAt" },
                values: new object[,]
                {
                    { 1, "ivan@example.com", "Иван Иванов", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, "anna@example.com", "Анна Петрова", new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, "petr@example.com", "Пётр Сидоров", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, "maria@example.com", "Мария Орлова", new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, "oleg@example.com", "Олег Смирнов", new DateTime(2025, 1, 25, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Quizzes",
                columns: new[] { "Id", "AuthorId", "Category", "CreatedAt", "Description", "IsPublished", "TimeLimitSeconds", "Title" },
                values: new object[,]
                {
                    { 1, 1, "Программирование", new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Базовые вопросы по языку C#", true, 600, "Основы C#" },
                    { 2, 2, "История", new DateTime(2025, 2, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Ключевые события истории России", true, 900, "История России" },
                    { 3, 3, "География", new DateTime(2025, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Столицы и страны мира", true, 480, "Мировая география" },
                    { 4, 4, "Логика", new DateTime(2025, 2, 7, 0, 0, 0, 0, DateTimeKind.Utc), "Задачи на логику", false, 1200, "Логика и мышление" },
                    { 5, 5, "Базы данных", new DateTime(2025, 2, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Основы реляционных баз данных", true, 700, "SQL для начинающих" }
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "OrderIndex", "Points", "QuizId", "Text" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, "Какой тип данных используется для целых чисел в C#?" },
                    { 2, 2, 1, 1, "Что означает ключевое слово 'var'?" },
                    { 3, 1, 2, 2, "В каком году произошло Крещение Руси?" },
                    { 4, 1, 1, 3, "Какая река самая длинная в мире?" },
                    { 5, 1, 2, 5, "Что такое первичный ключ в SQL?" }
                });

            migrationBuilder.InsertData(
                table: "AnswerOptions",
                columns: new[] { "Id", "IsCorrect", "QuestionId", "Text" },
                values: new object[,]
                {
                    { 1, true, 1, "int" },
                    { 2, false, 1, "string" },
                    { 3, true, 2, "Неявное указание типа переменной" },
                    { 4, true, 3, "988 год" },
                    { 5, true, 4, "Амазонка" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnswerOptions_QuestionId",
                table: "AnswerOptions",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_QuizId",
                table: "Questions",
                column: "QuizId");

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_AuthorId",
                table: "Quizzes",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnswerOptions");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "Quizzes");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
