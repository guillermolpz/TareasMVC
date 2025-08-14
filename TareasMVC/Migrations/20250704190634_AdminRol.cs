using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TareasMVC.Migrations
{
    /// <inheritdoc />
    public partial class AdminRol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            IF NOT EXISTS(Select Id from AspNetRoles where id='d90a061f-daa0-4ab5-85cb-a77d683e421d')
            BEGIN
            INSERT AspNetRoles(Id, [Name],[NormalizedName])
            VALUES ('d90a061f-daa0-4ab5-85cb-a77d683e421d','admin','ADMIN')
            END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM AspNetRoles WHERE Id='d90a061f-daa0-4ab5-85cb-a77d683e421d'");
        }
    }
}
