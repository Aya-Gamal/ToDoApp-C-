using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ToDoAPP.shared.Migrations
{
    /// <inheritdoc />
    public partial class AddDescToCategorirs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "dbo",
                table: "Categories",
                type: "nvarchar(500)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Your Personal Tasks", "Personal" });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Your Work Tasks");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new string[0],
                values: new object[0]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                schema: "dbo",
                table: "Categories");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Prtsonal");
        }
    }
}
