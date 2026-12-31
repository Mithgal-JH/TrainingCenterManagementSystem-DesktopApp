using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingCenterManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class ChangeInheritanceToTPT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Users_TrainerId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_Registrations_Users_TraineeId",
                table: "Registrations");

            migrationBuilder.DropForeignKey(
                name: "FK_TraineeTrainingGroup_Users_TraineesId",
                table: "TraineeTrainingGroup");

            migrationBuilder.CreateTable(
                name: "Secretaries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Secretaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Secretaries_Users_Id",
                        column: x => x.Id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Trainees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trainees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Trainees_Users_Id",
                        column: x => x.Id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Trainers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trainers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Trainers_Users_Id",
                        column: x => x.Id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(
                "INSERT INTO [Secretaries] ([Id], [Username], [Password]) " +
                "SELECT [Id], [Username], [Password] FROM [Users] WHERE [Discriminator] = N'Secretary';");
            migrationBuilder.Sql(
                "INSERT INTO [Trainees] ([Id], [Phone]) " +
                "SELECT [Id], [Phone] FROM [Users] WHERE [Discriminator] = N'Trainee';");
            migrationBuilder.Sql(
                "INSERT INTO [Trainers] ([Id], [Salary]) " +
                "SELECT [Id], [Salary] FROM [Users] WHERE [Discriminator] = N'Trainer';");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "Users");
            migrationBuilder.DropColumn(
                name: "Password",
                table: "Users");
            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Users");
            migrationBuilder.DropColumn(
                name: "Salary",
                table: "Users");
            migrationBuilder.DropColumn(
                name: "Username",
                table: "Users");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Trainers_TrainerId",
                table: "Courses",
                column: "TrainerId",
                principalTable: "Trainers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
            migrationBuilder.AddForeignKey(
                name: "FK_Registrations_Trainees_TraineeId",
                table: "Registrations",
                column: "TraineeId",
                principalTable: "Trainees",
                principalColumn: "Id");
            migrationBuilder.AddForeignKey(
                name: "FK_TraineeTrainingGroup_Trainees_TraineesId",
                table: "TraineeTrainingGroup",
                column: "TraineesId",
                principalTable: "Trainees",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Trainers_TrainerId",
                table: "Courses");
            migrationBuilder.DropForeignKey(
                name: "FK_Registrations_Trainees_TraineeId",
                table: "Registrations");
            migrationBuilder.DropForeignKey(
                name: "FK_TraineeTrainingGroup_Trainees_TraineesId",
                table: "TraineeTrainingGroup");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "Users",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: false,
                defaultValue: "User");
            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
            migrationBuilder.AddColumn<decimal>(
                name: "Salary",
                table: "Users",
                type: "decimal(18,2)",
                nullable: true);
            migrationBuilder.AddColumn<string>(
                name: "Username",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE u SET [Discriminator] = N'Secretary', [Username] = s.[Username], [Password] = s.[Password] " +
                "FROM [Users] AS u INNER JOIN [Secretaries] AS s ON u.[Id] = s.[Id];");
            migrationBuilder.Sql(
                "UPDATE u SET [Discriminator] = N'Trainee', [Phone] = t.[Phone] " +
                "FROM [Users] AS u INNER JOIN [Trainees] AS t ON u.[Id] = t.[Id];");
            migrationBuilder.Sql(
                "UPDATE u SET [Discriminator] = N'Trainer', [Salary] = t.[Salary] " +
                "FROM [Users] AS u INNER JOIN [Trainers] AS t ON u.[Id] = t.[Id];");

            migrationBuilder.DropTable(name: "Secretaries");
            migrationBuilder.DropTable(name: "Trainees");
            migrationBuilder.DropTable(name: "Trainers");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Users_TrainerId",
                table: "Courses",
                column: "TrainerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
            migrationBuilder.AddForeignKey(
                name: "FK_Registrations_Users_TraineeId",
                table: "Registrations",
                column: "TraineeId",
                principalTable: "Users",
                principalColumn: "Id");
            migrationBuilder.AddForeignKey(
                name: "FK_TraineeTrainingGroup_Users_TraineesId",
                table: "TraineeTrainingGroup",
                column: "TraineesId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
