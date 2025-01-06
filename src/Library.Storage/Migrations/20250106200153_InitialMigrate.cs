using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Library.Storage.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigrate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "files",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    size = table.Column<long>(type: "bigint", nullable: false),
                    content_type = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_files", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "language_keys",
                columns: table => new
                {
                    key = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    description = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_language_keys", x => x.key);
                });

            migrationBuilder.CreateTable(
                name: "mail_templates",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    enabled = table.Column<bool>(type: "boolean", nullable: false),
                    type = table.Column<int>(type: "integer", nullable: false),
                    payment_days = table.Column<int[]>(type: "integer[]", nullable: true),
                    name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    subject_en = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    subject_tr = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    body_html_en = table.Column<string>(type: "text", maxLength: 2147483647, nullable: false),
                    body_html_tr = table.Column<string>(type: "text", maxLength: 2147483647, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mail_templates", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    first_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    last_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    password = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    password_set_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    type = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "languages",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    enabled = table.Column<bool>(type: "boolean", nullable: false),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    icon_id = table.Column<int>(type: "integer", nullable: true),
                    language_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    language_code = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    parent_id = table.Column<int>(type: "integer", nullable: true),
                    precompiled_json_id = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_languages", x => x.id);
                    table.ForeignKey(
                        name: "FK_languages_files_icon_id",
                        column: x => x.icon_id,
                        principalTable: "files",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_languages_files_precompiled_json_id",
                        column: x => x.precompiled_json_id,
                        principalTable: "files",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_languages_languages_parent_id",
                        column: x => x.parent_id,
                        principalTable: "languages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "mail_template_attachments",
                columns: table => new
                {
                    mail_template_id = table.Column<int>(type: "integer", nullable: false),
                    file_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mail_template_attachments", x => new { x.file_id, x.mail_template_id });
                    table.ForeignKey(
                        name: "FK_mail_template_attachments_files_file_id",
                        column: x => x.file_id,
                        principalTable: "files",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_mail_template_attachments_mail_templates_mail_template_id",
                        column: x => x.mail_template_id,
                        principalTable: "mail_templates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "mail_template_users",
                columns: table => new
                {
                    mail_template_id = table.Column<int>(type: "integer", nullable: false),
                    user_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mail_template_users", x => new { x.user_id, x.mail_template_id });
                    table.ForeignKey(
                        name: "FK_mail_template_users_mail_templates_mail_template_id",
                        column: x => x.mail_template_id,
                        principalTable: "mail_templates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_mail_template_users_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tokens",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    password = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    should_dispose = table.Column<bool>(type: "boolean", nullable: false),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    client_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tokens", x => x.id);
                    table.ForeignKey(
                        name: "FK_tokens_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "language_values",
                columns: table => new
                {
                    language_id = table.Column<int>(type: "integer", nullable: false),
                    key = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    value = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_language_values", x => new { x.key, x.language_id });
                    table.ForeignKey(
                        name: "FK_language_values_language_keys_key",
                        column: x => x.key,
                        principalTable: "language_keys",
                        principalColumn: "key",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_language_values_languages_language_id",
                        column: x => x.language_id,
                        principalTable: "languages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_language_keys_key",
                table: "language_keys",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_language_values_language_id",
                table: "language_values",
                column: "language_id");

            migrationBuilder.CreateIndex(
                name: "IX_languages_icon_id",
                table: "languages",
                column: "icon_id");

            migrationBuilder.CreateIndex(
                name: "IX_languages_parent_id",
                table: "languages",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "IX_languages_precompiled_json_id",
                table: "languages",
                column: "precompiled_json_id");

            migrationBuilder.CreateIndex(
                name: "IX_mail_template_attachments_mail_template_id",
                table: "mail_template_attachments",
                column: "mail_template_id");

            migrationBuilder.CreateIndex(
                name: "IX_mail_template_users_mail_template_id",
                table: "mail_template_users",
                column: "mail_template_id");

            migrationBuilder.CreateIndex(
                name: "IX_tokens_user_id",
                table: "tokens",
                column: "user_id");
            
            migrationBuilder.Sql(@"
                CREATE FUNCTION ""GetDependentLanguages""(
	                ida int
                ) RETURNS setof languages AS $$
	                WITH RECURSIVE dependent_languages AS (
		                SELECT c.*
		                FROM languages c
		                WHERE c.id = ida
		                UNION ALL
		                SELECT languages.* FROM languages
		                INNER JOIN dependent_languages dl ON dl.id = languages.parent_id
	                )
	                SELECT * FROM dependent_languages;
                $$ LANGUAGE SQL;
            ");
            
            migrationBuilder.Sql(@"INSERT INTO users VALUES (DEFAULT, 'Yasin Akin', 'Ayturan', 'akin@ayturan.com', '$2y$12$mNkyHJz8WhtmYH.gd4EYMerslpksh9e8eXXWHDSEFOS0Ofde.l.J2', '2019-09-25 20:46:08.010025+03', 512, '2019-09-25 20:46:08.010025+03', NULL)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION \"GetDependentLanguages\"");
            
            migrationBuilder.DropTable(
                name: "language_values");

            migrationBuilder.DropTable(
                name: "mail_template_attachments");

            migrationBuilder.DropTable(
                name: "mail_template_users");

            migrationBuilder.DropTable(
                name: "tokens");

            migrationBuilder.DropTable(
                name: "language_keys");

            migrationBuilder.DropTable(
                name: "languages");

            migrationBuilder.DropTable(
                name: "mail_templates");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "files");
        }
    }
}
