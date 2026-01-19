using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoftwareAccounting.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Компьютеры",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Владелец = table.Column<string>(type: "TEXT", nullable: false),
                    MacАдрес = table.Column<string>(type: "TEXT", nullable: false),
                    ДатаПроверки = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Компьютеры", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ПрограммныеПродукты",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Название = table.Column<string>(type: "TEXT", nullable: false),
                    ТипПО = table.Column<string>(type: "TEXT", nullable: false),
                    ТипЛицензии = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ПрограммныеПродукты", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "УстановленноеПО",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    КомпьютерId = table.Column<int>(type: "INTEGER", nullable: false),
                    ПрограммныйПродуктId = table.Column<int>(type: "INTEGER", nullable: true),
                    ДатаУстановки = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ТипЛицензии = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_УстановленноеПО", x => x.Id);
                    table.ForeignKey(
                        name: "FK_УстановленноеПО_Компьютеры_КомпьютерId",
                        column: x => x.КомпьютерId,
                        principalTable: "Компьютеры",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_УстановленноеПО_ПрограммныеПродукты_ПрограммныйПродуктId",
                        column: x => x.ПрограммныйПродуктId,
                        principalTable: "ПрограммныеПродукты",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_УстановленноеПО_КомпьютерId",
                table: "УстановленноеПО",
                column: "КомпьютерId");

            migrationBuilder.CreateIndex(
                name: "IX_УстановленноеПО_ПрограммныйПродуктId",
                table: "УстановленноеПО",
                column: "ПрограммныйПродуктId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "УстановленноеПО");

            migrationBuilder.DropTable(
                name: "Компьютеры");

            migrationBuilder.DropTable(
                name: "ПрограммныеПродукты");
        }
    }
}
