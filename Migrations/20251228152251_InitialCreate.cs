using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ProjectModelViewController.Migrations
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
                    Username = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    Password = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Username);
                });

            migrationBuilder.CreateTable(
                name: "Professors",
                columns: table => new
                {
                    Afm = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    Surname = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    Department = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    UsersUsername = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Professors", x => x.Afm);
                    table.ForeignKey(
                        name: "FK_Professors_Users_UsersUsername",
                        column: x => x.UsersUsername,
                        principalTable: "Users",
                        principalColumn: "Username",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Secretaries",
                columns: table => new
                {
                    PhoneNumber = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    Surname = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    Department = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    UsersUsername = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Secretaries", x => x.PhoneNumber);
                    table.ForeignKey(
                        name: "FK_Secretaries_Users_UsersUsername",
                        column: x => x.UsersUsername,
                        principalTable: "Users",
                        principalColumn: "Username",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    RegistrationNumber = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    Surname = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    Department = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    UsersUsername = table.Column<string>(type: "character varying(45)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.RegistrationNumber);
                    table.ForeignKey(
                        name: "FK_Students_Users_UsersUsername",
                        column: x => x.UsersUsername,
                        principalTable: "Users",
                        principalColumn: "Username",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CourseTitle = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    CourseSemester = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    ProfessorsAfm = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Courses_Professors_ProfessorsAfm",
                        column: x => x.ProfessorsAfm,
                        principalTable: "Professors",
                        principalColumn: "Afm",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseHasStudents",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "integer", nullable: false),
                    StudentsRegistrationNumber = table.Column<int>(type: "integer", nullable: false),
                    GradeCourseStudent = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseHasStudents", x => new { x.CourseId, x.StudentsRegistrationNumber });
                    table.ForeignKey(
                        name: "FK_CourseHasStudents_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseHasStudents_Students_StudentsRegistrationNumber",
                        column: x => x.StudentsRegistrationNumber,
                        principalTable: "Students",
                        principalColumn: "RegistrationNumber",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourseHasStudents_StudentsRegistrationNumber",
                table: "CourseHasStudents",
                column: "StudentsRegistrationNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_ProfessorsAfm",
                table: "Courses",
                column: "ProfessorsAfm");

            migrationBuilder.CreateIndex(
                name: "IX_Professors_UsersUsername",
                table: "Professors",
                column: "UsersUsername");

            migrationBuilder.CreateIndex(
                name: "IX_Secretaries_UsersUsername",
                table: "Secretaries",
                column: "UsersUsername");

            migrationBuilder.CreateIndex(
                name: "IX_Students_UsersUsername",
                table: "Students",
                column: "UsersUsername");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseHasStudents");

            migrationBuilder.DropTable(
                name: "Secretaries");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Professors");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
