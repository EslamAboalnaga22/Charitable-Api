using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CheritableApi_CleanArch_CQRS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UploadPhotoToServer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Image",
                table: "Members",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Image",
                table: "Members");
        }
    }
}
