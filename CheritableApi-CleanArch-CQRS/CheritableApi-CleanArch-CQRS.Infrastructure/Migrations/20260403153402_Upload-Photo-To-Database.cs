using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CheritableApi_CleanArch_CQRS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UploadPhotoToDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Image",
                table: "Families",
                type: "varbinary(max)",
                nullable: false,
                defaultValue: new byte[0]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Image",
                table: "Families");
        }
    }
}
