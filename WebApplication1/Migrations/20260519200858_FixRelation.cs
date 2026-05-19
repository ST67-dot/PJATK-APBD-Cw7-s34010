using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class FixRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Components_ComponentManufacturers_ComponentManufacturersId",
                table: "Components");

            migrationBuilder.DropForeignKey(
                name: "FK_Components_ComponentTypes_ComponentTypesId",
                table: "Components");

            migrationBuilder.RenameColumn(
                name: "ComponentTypesId",
                table: "Components",
                newName: "ComponentTypeId");

            migrationBuilder.RenameColumn(
                name: "ComponentManufacturersId",
                table: "Components",
                newName: "ComponentManufacturerId");

            migrationBuilder.RenameIndex(
                name: "IX_Components_ComponentTypesId",
                table: "Components",
                newName: "IX_Components_ComponentTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Components_ComponentManufacturersId",
                table: "Components",
                newName: "IX_Components_ComponentManufacturerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Components_ComponentManufacturers_ComponentManufacturerId",
                table: "Components",
                column: "ComponentManufacturerId",
                principalTable: "ComponentManufacturers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Components_ComponentTypes_ComponentTypeId",
                table: "Components",
                column: "ComponentTypeId",
                principalTable: "ComponentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Components_ComponentManufacturers_ComponentManufacturerId",
                table: "Components");

            migrationBuilder.DropForeignKey(
                name: "FK_Components_ComponentTypes_ComponentTypeId",
                table: "Components");

            migrationBuilder.RenameColumn(
                name: "ComponentTypeId",
                table: "Components",
                newName: "ComponentTypesId");

            migrationBuilder.RenameColumn(
                name: "ComponentManufacturerId",
                table: "Components",
                newName: "ComponentManufacturersId");

            migrationBuilder.RenameIndex(
                name: "IX_Components_ComponentTypeId",
                table: "Components",
                newName: "IX_Components_ComponentTypesId");

            migrationBuilder.RenameIndex(
                name: "IX_Components_ComponentManufacturerId",
                table: "Components",
                newName: "IX_Components_ComponentManufacturersId");

            migrationBuilder.AddForeignKey(
                name: "FK_Components_ComponentManufacturers_ComponentManufacturersId",
                table: "Components",
                column: "ComponentManufacturersId",
                principalTable: "ComponentManufacturers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Components_ComponentTypes_ComponentTypesId",
                table: "Components",
                column: "ComponentTypesId",
                principalTable: "ComponentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
