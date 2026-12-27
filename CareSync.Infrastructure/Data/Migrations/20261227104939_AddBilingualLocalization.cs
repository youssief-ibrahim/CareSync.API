using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareSync.Infrastructure.Data.Migrations
{
    public partial class AddBilingualLocalization : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Departments",
                newName: "NameEn");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Departments",
                newName: "DescriptionEn");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Specialties",
                newName: "NameEn");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Specialties",
                newName: "DescriptionEn");

            migrationBuilder.RenameColumn(
                name: "Bio",
                table: "Doctors",
                newName: "BioEn");

            migrationBuilder.RenameIndex(
                name: "IX_Departments_Name",
                table: "Departments",
                newName: "IX_Departments_NameEn");

            migrationBuilder.RenameIndex(
                name: "IX_Specialties_Name_DepartmentId",
                table: "Specialties",
                newName: "IX_Specialties_NameEn_DepartmentId");

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Departments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "Departments",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Specialties",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "Specialties",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BioAr",
                table: "Doctors",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE [Departments] SET [NameAr] = [NameEn], [DescriptionAr] = [DescriptionEn];
                UPDATE [Specialties] SET [NameAr] = [NameEn], [DescriptionAr] = [DescriptionEn];
                UPDATE [Doctors] SET [BioAr] = [BioEn];
                """);

            migrationBuilder.AlterColumn<string>(
                name: "NameAr",
                table: "Departments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DescriptionAr",
                table: "Departments",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NameAr",
                table: "Specialties",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DescriptionAr",
                table: "Specialties",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BioAr",
                table: "Doctors",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departments_NameAr",
                table: "Departments",
                column: "NameAr",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Specialties_NameAr_DepartmentId",
                table: "Specialties",
                columns: new[] { "NameAr", "DepartmentId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Departments_NameAr",
                table: "Departments");

            migrationBuilder.DropIndex(
                name: "IX_Specialties_NameAr_DepartmentId",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Departments");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "Departments");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "BioAr",
                table: "Doctors");

            migrationBuilder.RenameColumn(
                name: "NameEn",
                table: "Departments",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "DescriptionEn",
                table: "Departments",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "NameEn",
                table: "Specialties",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "DescriptionEn",
                table: "Specialties",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "BioEn",
                table: "Doctors",
                newName: "Bio");

            migrationBuilder.RenameIndex(
                name: "IX_Departments_NameEn",
                table: "Departments",
                newName: "IX_Departments_Name");

            migrationBuilder.RenameIndex(
                name: "IX_Specialties_NameEn_DepartmentId",
                table: "Specialties",
                newName: "IX_Specialties_Name_DepartmentId");
        }
    }
}
