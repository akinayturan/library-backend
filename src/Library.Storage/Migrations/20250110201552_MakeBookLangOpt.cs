using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.Storage.Migrations
{
    /// <inheritdoc />
    public partial class MakeBookLangOpt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_books_barcodes_barcode_id",
                table: "books");

            migrationBuilder.DropForeignKey(
                name: "FK_books_categories_category_id",
                table: "books");

            migrationBuilder.DropForeignKey(
                name: "FK_books_publishers_publisher_id",
                table: "books");

            migrationBuilder.AlterColumn<int>(
                name: "publisher_id",
                table: "books",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "category_id",
                table: "books",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "barcode_id",
                table: "books",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_books_barcodes_barcode_id",
                table: "books",
                column: "barcode_id",
                principalTable: "barcodes",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_books_categories_category_id",
                table: "books",
                column: "category_id",
                principalTable: "categories",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_books_publishers_publisher_id",
                table: "books",
                column: "publisher_id",
                principalTable: "publishers",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_books_barcodes_barcode_id",
                table: "books");

            migrationBuilder.DropForeignKey(
                name: "FK_books_categories_category_id",
                table: "books");

            migrationBuilder.DropForeignKey(
                name: "FK_books_publishers_publisher_id",
                table: "books");

            migrationBuilder.AlterColumn<int>(
                name: "publisher_id",
                table: "books",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "category_id",
                table: "books",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "barcode_id",
                table: "books",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_books_barcodes_barcode_id",
                table: "books",
                column: "barcode_id",
                principalTable: "barcodes",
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
    }
}
