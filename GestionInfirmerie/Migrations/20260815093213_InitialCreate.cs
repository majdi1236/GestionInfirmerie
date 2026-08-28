using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionInfirmerie.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Matricule = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Departement = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Poste = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateEmbauche = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Accidents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateAccident = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LieuAccident = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionAccident = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gravite = table.Column<int>(type: "int", nullable: false),
                    PartieCorpsAffectee = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ArretTravail = table.Column<bool>(type: "bit", nullable: false),
                    NombreJoursArret = table.Column<int>(type: "int", nullable: true),
                    MesuresPrises = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accidents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Accidents_Employes_EmployeId",
                        column: x => x.EmployeId,
                        principalTable: "Employes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Incidents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateIncident = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LieuIncident = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    DescriptionIncident = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActionCorrective = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Resolu = table.Column<bool>(type: "bit", nullable: false),
                    EmployeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incidents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Incidents_Employes_EmployeId",
                        column: x => x.EmployeId,
                        principalTable: "Employes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VisitesMedicales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateVisite = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TypeVisite = table.Column<int>(type: "int", nullable: false),
                    MedecinTraitant = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Observations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Aptitude = table.Column<int>(type: "int", nullable: false),
                    ProchaineVisite = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TraitementPrescrit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisitesMedicales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VisitesMedicales_Employes_EmployeId",
                        column: x => x.EmployeId,
                        principalTable: "Employes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Accidents_EmployeId",
                table: "Accidents",
                column: "EmployeId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_EmployeId",
                table: "Incidents",
                column: "EmployeId");

            migrationBuilder.CreateIndex(
                name: "IX_VisitesMedicales_EmployeId",
                table: "VisitesMedicales",
                column: "EmployeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Accidents");

            migrationBuilder.DropTable(
                name: "Incidents");

            migrationBuilder.DropTable(
                name: "VisitesMedicales");

            migrationBuilder.DropTable(
                name: "Employes");
        }
    }
}
