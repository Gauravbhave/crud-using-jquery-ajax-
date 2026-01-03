using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace jquery_ajax_crud.Migrations
{
    public partial class alldropdowncreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "city_id",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "country_id",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "state_id",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "villege_id",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Create Countries table
            migrationBuilder.CreateTable(
                name: "Mycountries",
                columns: table => new
                {
                    country_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    country_name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mycountries", x => x.country_id);
                });

            // Create States table
            migrationBuilder.CreateTable(
                name: "Mystates",
                columns: table => new
                {
                    state_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    state_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    country_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mystates", x => x.state_id);
                    table.ForeignKey(
                        name: "FK_Mystates_Mycountries_country_id",
                        column: x => x.country_id,
                        principalTable: "Mycountries",
                        principalColumn: "country_id",
                        onDelete: ReferentialAction.Restrict); // NO CASCADE
                });

            // Create Cities table
            migrationBuilder.CreateTable(
                name: "Mycities",
                columns: table => new
                {
                    city_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    city_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    state_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mycities", x => x.city_id);
                    table.ForeignKey(
                        name: "FK_Mycities_Mystates_state_id",
                        column: x => x.state_id,
                        principalTable: "Mystates",
                        principalColumn: "state_id",
                        onDelete: ReferentialAction.Restrict); // NO CASCADE
                });

            // Create Villages table
            migrationBuilder.CreateTable(
                name: "Myvilleges",
                columns: table => new
                {
                    villege_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    villege_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    city_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Myvilleges", x => x.villege_id);
                    table.ForeignKey(
                        name: "FK_Myvilleges_Mycities_city_id",
                        column: x => x.city_id,
                        principalTable: "Mycities",
                        principalColumn: "city_id",
                        onDelete: ReferentialAction.Restrict); // NO CASCADE
                });

            // Create indexes for Students table
            migrationBuilder.CreateIndex(
                name: "IX_Students_city_id",
                table: "Students",
                column: "city_id");

            migrationBuilder.CreateIndex(
                name: "IX_Students_country_id",
                table: "Students",
                column: "country_id");

            migrationBuilder.CreateIndex(
                name: "IX_Students_state_id",
                table: "Students",
                column: "state_id");

            migrationBuilder.CreateIndex(
                name: "IX_Students_villege_id",
                table: "Students",
                column: "villege_id");

            migrationBuilder.CreateIndex(
                name: "IX_Mycities_state_id",
                table: "Mycities",
                column: "state_id");

            migrationBuilder.CreateIndex(
                name: "IX_Mystates_country_id",
                table: "Mystates",
                column: "country_id");

            migrationBuilder.CreateIndex(
                name: "IX_Myvilleges_city_id",
                table: "Myvilleges",
                column: "city_id");

            // Add foreign keys to Students table with Restrict
            migrationBuilder.AddForeignKey(
                name: "FK_Students_Mycities_city_id",
                table: "Students",
                column: "city_id",
                principalTable: "Mycities",
                principalColumn: "city_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Mycountries_country_id",
                table: "Students",
                column: "country_id",
                principalTable: "Mycountries",
                principalColumn: "country_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Mystates_state_id",
                table: "Students",
                column: "state_id",
                principalTable: "Mystates",
                principalColumn: "state_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Myvilleges_villege_id",
                table: "Students",
                column: "villege_id",
                principalTable: "Myvilleges",
                principalColumn: "villege_id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Mycities_city_id",
                table: "Students");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Mycountries_country_id",
                table: "Students");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Mystates_state_id",
                table: "Students");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Myvilleges_villege_id",
                table: "Students");

            migrationBuilder.DropTable(name: "Myvilleges");
            migrationBuilder.DropTable(name: "Mycities");
            migrationBuilder.DropTable(name: "Mystates");
            migrationBuilder.DropTable(name: "Mycountries");

            migrationBuilder.DropIndex(name: "IX_Students_city_id", table: "Students");
            migrationBuilder.DropIndex(name: "IX_Students_country_id", table: "Students");
            migrationBuilder.DropIndex(name: "IX_Students_state_id", table: "Students");
            migrationBuilder.DropIndex(name: "IX_Students_villege_id", table: "Students");

            migrationBuilder.DropColumn(name: "city_id", table: "Students");
            migrationBuilder.DropColumn(name: "country_id", table: "Students");
            migrationBuilder.DropColumn(name: "state_id", table: "Students");
            migrationBuilder.DropColumn(name: "villege_id", table: "Students");
        }
    }
}
