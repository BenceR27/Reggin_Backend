using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Reggin.Api.Migrations.Postgres
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    BadgeText = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    BadgeColor = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Brand = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Model = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Year = table.Column<int>(type: "integer", nullable: false),
                    Km = table.Column<int>(type: "integer", nullable: false),
                    Fuel = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    PriceHuf = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    RefreshTokenHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sessions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "BadgeColor", "BadgeText", "Brand", "Fuel", "ImageUrl", "Km", "Model", "PriceHuf", "Year" },
                values: new object[,]
                {
                    { 1, "green", "Kiemelt", "BMW", "Dízel", "https://images.unsplash.com/photo-1760713164476-7eb5063b3d07?w=600&h=400&fit=crop&auto=format", 48200, "5-ös sorozat 520d", 12900000, 2021 },
                    { 2, "navy", "Új hirdetés", "Mercedes-Benz", "Benzin", "https://images.unsplash.com/photo-1763933356125-69476dc6eb5d?w=600&h=400&fit=crop&auto=format", 62500, "C 200 AMG Line", 11500000, 2020 },
                    { 3, null, null, "Audi", "Dízel", "https://images.unsplash.com/photo-1770172505111-9310d8f13bea?w=600&h=400&fit=crop&auto=format", 31000, "A6 40 TDI S tronic", 14200000, 2022 },
                    { 4, "orange", "Ár csökkent", "Volkswagen", "Dízel", "https://images.unsplash.com/photo-1692406069831-0bb7ea297645?w=600&h=400&fit=crop&auto=format", 55800, "Passat 2.0 TDI Business", 8800000, 2021 },
                    { 5, "green", "Kiemelt", "Toyota", "Hibrid", "https://images.unsplash.com/photo-1762026846208-946fe48e96e1?w=600&h=400&fit=crop&auto=format", 18400, "RAV4 2.5 Hybrid AWD", 16500000, 2023 },
                    { 6, null, null, "Skoda", "Dízel", "https://images.unsplash.com/photo-1643142314913-0cf633d9bbb5?w=600&h=400&fit=crop&auto=format", 78300, "Octavia 2.0 TDI Scout", 7000000, 2020 },
                    { 7, null, null, "BMW", "Benzin", "https://images.unsplash.com/photo-1760713164476-7eb5063b3d07?w=600&h=400&fit=crop&auto=format", 89400, "320i M Sport", 9400000, 2019 },
                    { 8, "navy", "Új hirdetés", "Audi", "Benzin", "https://images.unsplash.com/photo-1770172505111-9310d8f13bea?w=600&h=400&fit=crop&auto=format", 44100, "Q5 45 TFSI quattro", 15800000, 2021 },
                    { 9, null, null, "Toyota", "Hibrid", "https://images.unsplash.com/photo-1762026846208-946fe48e96e1?w=600&h=400&fit=crop&auto=format", 27600, "Corolla 1.8 Hybrid", 7900000, 2022 },
                    { 10, "green", "Kiemelt", "Tesla", "Elektromos", "https://images.unsplash.com/photo-1692406069831-0bb7ea297645?w=600&h=400&fit=crop&auto=format", 35200, "Model 3 Long Range", 17900000, 2022 },
                    { 11, "orange", "Ár csökkent", "Skoda", "Benzin", "https://images.unsplash.com/photo-1643142314913-0cf633d9bbb5?w=600&h=400&fit=crop&auto=format", 96700, "Superb 2.0 TSI L&K", 6200000, 2019 },
                    { 12, null, null, "Volvo", "Dízel", "https://images.unsplash.com/photo-1763933356125-69476dc6eb5d?w=600&h=400&fit=crop&auto=format", 52900, "XC60 B4 Momentum", 13300000, 2021 }
                });

            // The cars above have fixed ids, so move the id counter past them for future inserts.
            migrationBuilder.Sql("SELECT setval(pg_get_serial_sequence('\"Cars\"', 'Id'), (SELECT MAX(\"Id\") FROM \"Cars\"))");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_RefreshTokenHash",
                table: "Sessions",
                column: "RefreshTokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_UserId",
                table: "Sessions",
                column: "UserId");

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
                name: "Cars");

            migrationBuilder.DropTable(
                name: "Sessions");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
