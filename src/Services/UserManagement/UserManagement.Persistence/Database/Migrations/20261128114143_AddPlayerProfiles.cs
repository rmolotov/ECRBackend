using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Persistence.Database.Migrations
{
    // Hand-edited after scaffolding:
    // - text -> uuid conversion is raw SQL with USING, foreign keys are dropped around it
    //   (PostgreSQL can't alter a referenced key otherwise);
    // - NickName is moved from AspNetUsers to PlayerProfiles before the column is dropped;
    // - Level is dropped without migration: progression moves to a separate service.
    /// <inheritdoc />
    public partial class AddPlayerProfiles : Migration
    {
        private static readonly (string Name, string Table, string Column, string PrincipalTable)[] IdentityForeignKeys =
        [
            ("FK_AspNetRoleClaims_AspNetRoles_RoleId", "AspNetRoleClaims", "RoleId", "AspNetRoles"),
            ("FK_AspNetUserClaims_AspNetUsers_UserId", "AspNetUserClaims", "UserId", "AspNetUsers"),
            ("FK_AspNetUserLogins_AspNetUsers_UserId", "AspNetUserLogins", "UserId", "AspNetUsers"),
            ("FK_AspNetUserRoles_AspNetRoles_RoleId", "AspNetUserRoles", "RoleId", "AspNetRoles"),
            ("FK_AspNetUserRoles_AspNetUsers_UserId", "AspNetUserRoles", "UserId", "AspNetUsers"),
            ("FK_AspNetUserTokens_AspNetUsers_UserId", "AspNetUserTokens", "UserId", "AspNetUsers")
        ];

        private static readonly (string Table, string Column)[] IdentityKeyColumns =
        [
            ("AspNetUsers", "Id"),
            ("AspNetRoles", "Id"),
            ("AspNetRoleClaims", "RoleId"),
            ("AspNetUserClaims", "UserId"),
            ("AspNetUserLogins", "UserId"),
            ("AspNetUserRoles", "RoleId"),
            ("AspNetUserRoles", "UserId"),
            ("AspNetUserTokens", "UserId")
        ];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DropIdentityForeignKeys(migrationBuilder);

            AlterIdentityKeyColumns(migrationBuilder, "uuid");
            AddIdentityForeignKeys(migrationBuilder);

            migrationBuilder.CreateTable(
                name: "PlayerProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NickName = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    NormalizedNickName = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    AvatarUrl = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlayerProfiles_AspNetUsers_Id",
                        column: x => x.Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Nicknames were not unique before: the first user (by id) keeps it, the rest get "Player<8 hex>",
            // the same format as PlayerProfileRules.GenerateDefaultNickName.
            migrationBuilder.Sql("""
                INSERT INTO "PlayerProfiles" ("Id", "NickName", "NormalizedNickName", "CreatedAt")
                SELECT u."Id",
                       CASE WHEN u.rn = 1 THEN u."NickName" ELSE u.generated END,
                       LOWER(CASE WHEN u.rn = 1 THEN u."NickName" ELSE u.generated END),
                       NOW()
                FROM (
                    SELECT "Id", "NickName",
                           'Player' || SUBSTRING(REPLACE("Id"::text, '-', '') FROM 1 FOR 8) AS generated,
                           ROW_NUMBER() OVER (PARTITION BY LOWER("NickName") ORDER BY "Id") AS rn
                    FROM "AspNetUsers"
                ) AS u;
                """);

            migrationBuilder.DropColumn(
                name: "Level",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "NickName",
                table: "AspNetUsers");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerProfiles_NormalizedNickName",
                table: "PlayerProfiles",
                column: "NormalizedNickName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Level",
                table: "AspNetUsers",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "NickName",
                table: "AspNetUsers",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE "AspNetUsers" AS u
                SET "NickName" = p."NickName"
                FROM "PlayerProfiles" AS p
                WHERE p."Id" = u."Id";
                """);

            migrationBuilder.DropTable(
                name: "PlayerProfiles");

            DropIdentityForeignKeys(migrationBuilder);

            AlterIdentityKeyColumns(migrationBuilder, "text");
            AddIdentityForeignKeys(migrationBuilder);
        }

        // AlterColumn emits "TYPE uuid" without USING, which PostgreSQL rejects for text -> uuid.
        private static void AlterIdentityKeyColumns(MigrationBuilder migrationBuilder, string type)
        {
            foreach (var (table, column) in IdentityKeyColumns)
                migrationBuilder.Sql(
                    $"ALTER TABLE \"{table}\" ALTER COLUMN \"{column}\" TYPE {type} USING \"{column}\"::{type};");
        }

        private static void DropIdentityForeignKeys(MigrationBuilder migrationBuilder)
        {
            foreach (var (name, table, _, _) in IdentityForeignKeys)
                migrationBuilder.DropForeignKey(name: name, table: table);
        }

        private static void AddIdentityForeignKeys(MigrationBuilder migrationBuilder)
        {
            foreach (var (name, table, column, principalTable) in IdentityForeignKeys)
                migrationBuilder.AddForeignKey(
                    name: name,
                    table: table,
                    column: column,
                    principalTable: principalTable,
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
        }
    }
}
