using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Player2.Migrations
{
    /// <inheritdoc />
    public partial class AddNextVideoUrlToVideoModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NextVideoUrl",
                table: "Videos",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NextVideoUrl",
                table: "Videos");
        }
    }
}
