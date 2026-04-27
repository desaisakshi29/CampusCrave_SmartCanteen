using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusCrave_SmartCanteen.Migrations
{
    public partial class AddMenuItemsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add Status column to Orders table only if it doesn't already exist
            migrationBuilder.Sql(@"IF NOT EXISTS (
    SELECT * FROM sys.columns
    WHERE Name = N'Status' AND Object_ID = Object_ID(N'[dbo].[Orders]')
)
BEGIN
    ALTER TABLE [dbo].[Orders] ADD [Status] nvarchar(max) NOT NULL CONSTRAINT DF_Orders_Status DEFAULT('')
END");

            // Create MenuItems table
            migrationBuilder.CreateTable(
                name: "MenuItems",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    StallId = table.Column<int>(type: "int", nullable: false),

                    ItemName = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),

                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItems", x => x.ItemId);

                    table.ForeignKey(
                        name: "FK_MenuItems_Stalls_StallId",
                        column: x => x.StallId,
                        principalTable: "Stalls",
                        principalColumn: "StallId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_StallId",
                table: "MenuItems",
                column: "StallId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MenuItems");

            // Drop Status column from Orders table only if it exists
            migrationBuilder.Sql(@"IF EXISTS (
    SELECT * FROM sys.columns
    WHERE Name = N'Status' AND Object_ID = Object_ID(N'[dbo].[Orders]')
)
BEGIN
    ALTER TABLE [dbo].[Orders] DROP CONSTRAINT IF EXISTS DF_Orders_Status; -- remove default constraint if present
    ALTER TABLE [dbo].[Orders] DROP COLUMN [Status];
END");
        }
    }
}