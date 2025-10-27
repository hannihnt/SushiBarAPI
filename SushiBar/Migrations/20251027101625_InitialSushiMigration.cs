using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SushiBarAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialSushiMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImgUrl",
                table: "Sushis",
                newName: "Img_Url");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Img_Url",
                table: "Sushis",
                newName: "ImgUrl");
        }
    }
}
