using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project_v.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Groupe",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Annee = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groupe", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StatutBulletin",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Nom = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatutBulletin", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StatutSoumission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Nom = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatutSoumission", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Utilisateur",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prenom = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: false),
                    MotDePasseHash = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: false),
                    Role = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateur", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Admin",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Salary = table.Column<float>(type: "real", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admin", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Admin_Utilisateur",
                        column: x => x.Id,
                        principalTable: "Utilisateur",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Etudiant",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Apogee = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Niveau = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    GroupeId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etudiant", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Etudiant_Groupe",
                        column: x => x.GroupeId,
                        principalTable: "Groupe",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Etudiant_Utilisateur",
                        column: x => x.Id,
                        principalTable: "Utilisateur",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Professeur",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Specialite = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Professeur", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Professeur_Utilisateur",
                        column: x => x.Id,
                        principalTable: "Utilisateur",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmploiDuTemps",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Semestre = table.Column<int>(type: "int", nullable: false),
                    AdminId = table.Column<long>(type: "bigint", nullable: false),
                    GroupeId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmploiDuTemps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Emploi_Admin",
                        column: x => x.AdminId,
                        principalTable: "Admin",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Emploi_Groupe",
                        column: x => x.GroupeId,
                        principalTable: "Groupe",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Bulletin",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Semestre = table.Column<int>(type: "int", nullable: false),
                    DateGeneration = table.Column<DateTime>(type: "datetime", nullable: false),
                    Statut = table.Column<int>(type: "int", nullable: false),
                    EtudiantId = table.Column<long>(type: "bigint", nullable: false),
                    AdminId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bulletin", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bulletin_Admin",
                        column: x => x.AdminId,
                        principalTable: "Admin",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Bulletin_Etud",
                        column: x => x.EtudiantId,
                        principalTable: "Etudiant",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Bulletin_Statut",
                        column: x => x.Statut,
                        principalTable: "StatutBulletin",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Exercice",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titre = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    DatePublication = table.Column<DateTime>(type: "datetime", nullable: false),
                    DateLimite = table.Column<DateTime>(type: "datetime", nullable: false),
                    ProfesseurId = table.Column<long>(type: "bigint", nullable: false),
                    GroupeId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exercice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Exercice_Groupe",
                        column: x => x.GroupeId,
                        principalTable: "Groupe",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Exercice_Prof",
                        column: x => x.ProfesseurId,
                        principalTable: "Professeur",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Seance",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JourSemaine = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    HeureDebut = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    HeureFin = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Salle = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    EmploiDuTempsId = table.Column<long>(type: "bigint", nullable: false),
                    ProfesseurId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Seance_Emploi",
                        column: x => x.EmploiDuTempsId,
                        principalTable: "EmploiDuTemps",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Seance_Prof",
                        column: x => x.ProfesseurId,
                        principalTable: "Professeur",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Note",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Valeur = table.Column<double>(type: "float", nullable: false),
                    EtudiantId = table.Column<long>(type: "bigint", nullable: false),
                    BulletinId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Note", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Note_Bulletin",
                        column: x => x.BulletinId,
                        principalTable: "Bulletin",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Note_Etudiant",
                        column: x => x.EtudiantId,
                        principalTable: "Etudiant",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QCMs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QCMs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QCMs_Exercice_Id",
                        column: x => x.Id,
                        principalTable: "Exercice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Redactions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Redactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Redactions_Exercice_Id",
                        column: x => x.Id,
                        principalTable: "Exercice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Soumission",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DatePublication = table.Column<DateTime>(type: "datetime", nullable: false),
                    DateLimite = table.Column<DateTime>(type: "datetime", nullable: false),
                    FichierPath = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: false),
                    Statut = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Note = table.Column<float>(type: "real", nullable: true),
                    ExerciceId = table.Column<long>(type: "bigint", nullable: false),
                    EtudiantId = table.Column<long>(type: "bigint", nullable: false),
                    StatutSoumissionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Soumission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Soumission_Etudiant",
                        column: x => x.EtudiantId,
                        principalTable: "Etudiant",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Soumission_Exo",
                        column: x => x.ExerciceId,
                        principalTable: "Exercice",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Soumission_StatutSoumission_StatutSoumissionId",
                        column: x => x.StatutSoumissionId,
                        principalTable: "StatutSoumission",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Question",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Enonce = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Points = table.Column<double>(type: "float", nullable: false),
                    QcmId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Question", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Question_QCM",
                        column: x => x.QcmId,
                        principalTable: "QCMs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Choix",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Libelle = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: false),
                    EstCorrect = table.Column<bool>(type: "bit", nullable: false),
                    QuestionId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Choix", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Choix_Question",
                        column: x => x.QuestionId,
                        principalTable: "Question",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bulletin_AdminId",
                table: "Bulletin",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_Bulletin_EtudiantId",
                table: "Bulletin",
                column: "EtudiantId");

            migrationBuilder.CreateIndex(
                name: "IX_Bulletin_Statut",
                table: "Bulletin",
                column: "Statut");

            migrationBuilder.CreateIndex(
                name: "IX_Choix_QuestionId",
                table: "Choix",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_EmploiDuTemps_AdminId",
                table: "EmploiDuTemps",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_EmploiDuTemps_GroupeId",
                table: "EmploiDuTemps",
                column: "GroupeId");

            migrationBuilder.CreateIndex(
                name: "IX_Etudiant_GroupeId",
                table: "Etudiant",
                column: "GroupeId");

            migrationBuilder.CreateIndex(
                name: "IX_Exercice_GroupeId",
                table: "Exercice",
                column: "GroupeId");

            migrationBuilder.CreateIndex(
                name: "IX_Exercice_ProfesseurId",
                table: "Exercice",
                column: "ProfesseurId");

            migrationBuilder.CreateIndex(
                name: "IX_Note_BulletinId",
                table: "Note",
                column: "BulletinId");

            migrationBuilder.CreateIndex(
                name: "IX_Note_EtudiantId",
                table: "Note",
                column: "EtudiantId");

            migrationBuilder.CreateIndex(
                name: "IX_Question_QcmId",
                table: "Question",
                column: "QcmId");

            migrationBuilder.CreateIndex(
                name: "IX_Seance_EmploiDuTempsId",
                table: "Seance",
                column: "EmploiDuTempsId");

            migrationBuilder.CreateIndex(
                name: "IX_Seance_ProfesseurId",
                table: "Seance",
                column: "ProfesseurId");

            migrationBuilder.CreateIndex(
                name: "IX_Soumission_EtudiantId",
                table: "Soumission",
                column: "EtudiantId");

            migrationBuilder.CreateIndex(
                name: "IX_Soumission_ExerciceId",
                table: "Soumission",
                column: "ExerciceId");

            migrationBuilder.CreateIndex(
                name: "IX_Soumission_StatutSoumissionId",
                table: "Soumission",
                column: "StatutSoumissionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Choix");

            migrationBuilder.DropTable(
                name: "Note");

            migrationBuilder.DropTable(
                name: "Redactions");

            migrationBuilder.DropTable(
                name: "Seance");

            migrationBuilder.DropTable(
                name: "Soumission");

            migrationBuilder.DropTable(
                name: "Question");

            migrationBuilder.DropTable(
                name: "Bulletin");

            migrationBuilder.DropTable(
                name: "EmploiDuTemps");

            migrationBuilder.DropTable(
                name: "StatutSoumission");

            migrationBuilder.DropTable(
                name: "QCMs");

            migrationBuilder.DropTable(
                name: "Etudiant");

            migrationBuilder.DropTable(
                name: "StatutBulletin");

            migrationBuilder.DropTable(
                name: "Admin");

            migrationBuilder.DropTable(
                name: "Exercice");

            migrationBuilder.DropTable(
                name: "Groupe");

            migrationBuilder.DropTable(
                name: "Professeur");

            migrationBuilder.DropTable(
                name: "Utilisateur");
        }
    }
}
