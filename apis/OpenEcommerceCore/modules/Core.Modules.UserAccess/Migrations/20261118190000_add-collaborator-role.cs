using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Core.Modules.UserAccess.Infrastructure.Contexts;

#nullable disable

namespace Core.Modules.UserAccess.Migrations
{
    [DbContext(typeof(UserAccessContext))]
    [Migration("20261118190000_add-collaborator-role")]
    public class AddCollaboratorRole : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Collaborators",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Role",
                table: "Collaborators");
        }
    }
}
