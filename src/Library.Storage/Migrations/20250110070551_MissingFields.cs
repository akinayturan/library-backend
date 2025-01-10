using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Library.Storage.Migrations
{
    /// <inheritdoc />
    public partial class MissingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "barcode",
                table: "books",
                newName: "page_count");

            migrationBuilder.AddColumn<int>(
                name: "barcode_id",
                table: "books",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "book_language_id",
                table: "books",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "category_id",
                table: "books",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "fixture",
                table: "books",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "loan",
                table: "books",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "location",
                table: "books",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "photocopy",
                table: "books",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "publisher_id",
                table: "books",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "vip",
                table: "books",
                type: "boolean",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "barcodes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    name_en = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    name_tr = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_barcodes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "book_languages",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    name_en = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    name_tr = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_book_languages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    name_en = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    name_tr = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "publishers",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_publishers", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_books_barcode_id",
                table: "books",
                column: "barcode_id");

            migrationBuilder.CreateIndex(
                name: "IX_books_book_language_id",
                table: "books",
                column: "book_language_id");

            migrationBuilder.CreateIndex(
                name: "IX_books_category_id",
                table: "books",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_books_publisher_id",
                table: "books",
                column: "publisher_id");

            migrationBuilder.AddForeignKey(
                name: "FK_books_barcodes_barcode_id",
                table: "books",
                column: "barcode_id",
                principalTable: "barcodes",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_books_book_languages_book_language_id",
                table: "books",
                column: "book_language_id",
                principalTable: "book_languages",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_books_categories_category_id",
                table: "books",
                column: "category_id",
                principalTable: "categories",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_books_publishers_publisher_id",
                table: "books",
                column: "publisher_id",
                principalTable: "publishers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_books_barcodes_barcode_id",
                table: "books");

            migrationBuilder.DropForeignKey(
                name: "FK_books_book_languages_book_language_id",
                table: "books");

            migrationBuilder.DropForeignKey(
                name: "FK_books_categories_category_id",
                table: "books");

            migrationBuilder.DropForeignKey(
                name: "FK_books_publishers_publisher_id",
                table: "books");

            migrationBuilder.DropTable(
                name: "barcodes");

            migrationBuilder.DropTable(
                name: "book_languages");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropTable(
                name: "publishers");

            migrationBuilder.DropIndex(
                name: "IX_books_barcode_id",
                table: "books");

            migrationBuilder.DropIndex(
                name: "IX_books_book_language_id",
                table: "books");

            migrationBuilder.DropIndex(
                name: "IX_books_category_id",
                table: "books");

            migrationBuilder.DropIndex(
                name: "IX_books_publisher_id",
                table: "books");

            migrationBuilder.DropColumn(
                name: "barcode_id",
                table: "books");

            migrationBuilder.DropColumn(
                name: "book_language_id",
                table: "books");

            migrationBuilder.DropColumn(
                name: "category_id",
                table: "books");

            migrationBuilder.DropColumn(
                name: "fixture",
                table: "books");

            migrationBuilder.DropColumn(
                name: "loan",
                table: "books");

            migrationBuilder.DropColumn(
                name: "location",
                table: "books");

            migrationBuilder.DropColumn(
                name: "photocopy",
                table: "books");

            migrationBuilder.DropColumn(
                name: "publisher_id",
                table: "books");

            migrationBuilder.DropColumn(
                name: "vip",
                table: "books");

            migrationBuilder.RenameColumn(
                name: "page_count",
                table: "books",
                newName: "barcode");
        }
    }
}
