using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrystalGrowthNotebook.Migrations
{
    /// <inheritdoc />
    public partial class AutoMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CGNotes",
                columns: table => new
                {
                    CGNoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineName = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    Dopants = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    DopantAmount = table.Column<float>(type: "real", nullable: true),
                    ppm = table.Column<int>(type: "int", nullable: true),
                    CrystalLot = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true),
                    Operator = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    PelletFeed = table.Column<int>(type: "int", nullable: true),
                    PelletLot1 = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    PelletLot2 = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    PelletLot3 = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    CulletFeed = table.Column<int>(type: "int", nullable: true),
                    CulletLot1 = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    CulletLot2 = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    CulletLot3 = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    CrucibleName = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    CrucibleCount = table.Column<int>(type: "int", nullable: true),
                    DeltaT = table.Column<int>(type: "int", nullable: true),
                    InsideInsulationComposition = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    FurnaceCondition1 = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    FurnaceCondition2 = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    CrystalGrowthDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RingHeightPosition = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    BottomInsulationComposition = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    UsingDisk = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    GrowthStartTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    ShoulderEndTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    NeckingVoltage = table.Column<float>(type: "real", nullable: true),
                    GrowthVoltage = table.Column<float>(type: "real", nullable: true),
                    SeedHeightPosition = table.Column<float>(type: "real", nullable: true),
                    StartPullingSpeed = table.Column<float>(type: "real", nullable: true),
                    ShoulderEndPullingSpeed = table.Column<float>(type: "real", nullable: true),
                    LastPullingSpeed = table.Column<float>(type: "real", nullable: true),
                    FirstRotationalSpeed = table.Column<float>(type: "real", nullable: true),
                    ShoulderEndRotationalSpeed = table.Column<float>(type: "real", nullable: true),
                    LastRotationalSpeed = table.Column<float>(type: "real", nullable: true),
                    GravityCenterWC = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    HeightPositionWC = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    HeadDiameter = table.Column<int>(type: "int", nullable: true),
                    TailDiameter = table.Column<int>(type: "int", nullable: true),
                    OutputVoltage = table.Column<int>(type: "int", nullable: true),
                    OutputCurrent = table.Column<int>(type: "int", nullable: true),
                    LiquidLevel = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CGNotes", x => x.CGNoteId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CGNotes");
        }
    }
}
