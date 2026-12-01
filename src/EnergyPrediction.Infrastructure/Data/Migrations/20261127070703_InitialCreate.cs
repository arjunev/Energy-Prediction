using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnergyPrediction.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Buildings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2(0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Buildings", x => x.Id);
                    table.CheckConstraint("CK_Buildings_Name_NotBlank", "LEN(LTRIM(RTRIM([Name]))) > 0");
                });

            migrationBuilder.CreateTable(
                name: "ModelTrainingMetrics",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TrainedAtUtc = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    TrainingStartUtc = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    TrainingEndUtc = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    TestStartUtc = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    TestEndUtc = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    TrainingRowCount = table.Column<int>(type: "int", nullable: false),
                    TestRowCount = table.Column<int>(type: "int", nullable: false),
                    MeanAbsoluteError = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    RootMeanSquaredError = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    RSquared = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    BaselineMeanAbsoluteError = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    BaselineRootMeanSquaredError = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModelTrainingMetrics", x => x.Id);
                    table.CheckConstraint("CK_ModelTrainingMetrics_ErrorMetrics", "[MeanAbsoluteError] >= 0 AND [RootMeanSquaredError] >= 0");
                    table.CheckConstraint("CK_ModelTrainingMetrics_RowCounts", "[TrainingRowCount] > 0 AND [TestRowCount] > 0");
                });

            migrationBuilder.CreateTable(
                name: "EnergyConsumptionRecords",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Timestamp = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    BuildingId = table.Column<int>(type: "int", nullable: false),
                    Temperature = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    Humidity = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Occupancy = table.Column<int>(type: "int", nullable: false),
                    HourOfDay = table.Column<int>(type: "int", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    IsWeekend = table.Column<bool>(type: "bit", nullable: false),
                    EnergyConsumptionKwh = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnergyConsumptionRecords", x => x.Id);
                    table.CheckConstraint("CK_EnergyRecords_Consumption", "[EnergyConsumptionKwh] >= 0");
                    table.CheckConstraint("CK_EnergyRecords_DayOfWeek", "[DayOfWeek] >= 0 AND [DayOfWeek] <= 6");
                    table.CheckConstraint("CK_EnergyRecords_HourOfDay", "[HourOfDay] >= 0 AND [HourOfDay] <= 23");
                    table.CheckConstraint("CK_EnergyRecords_Humidity", "[Humidity] >= 0 AND [Humidity] <= 100");
                    table.CheckConstraint("CK_EnergyRecords_Occupancy", "[Occupancy] >= 0");
                    table.ForeignKey(
                        name: "FK_EnergyConsumptionRecords_Buildings_BuildingId",
                        column: x => x.BuildingId,
                        principalTable: "Buildings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PredictionRecords",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuildingId = table.Column<int>(type: "int", nullable: false),
                    PredictionTimestamp = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Temperature = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    Humidity = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Occupancy = table.Column<int>(type: "int", nullable: false),
                    HourOfDay = table.Column<int>(type: "int", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    IsWeekend = table.Column<bool>(type: "bit", nullable: false),
                    PreviousHourConsumptionKwh = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    PreviousDaySameHourConsumptionKwh = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    PredictedEnergyConsumptionKwh = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    ActualEnergyConsumptionKwh = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: true),
                    ModelName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2(0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PredictionRecords", x => x.Id);
                    table.CheckConstraint("CK_PredictionRecords_ActualEnergy", "[ActualEnergyConsumptionKwh] IS NULL OR [ActualEnergyConsumptionKwh] >= 0");
                    table.CheckConstraint("CK_PredictionRecords_DayOfWeek", "[DayOfWeek] >= 0 AND [DayOfWeek] <= 6");
                    table.CheckConstraint("CK_PredictionRecords_HourOfDay", "[HourOfDay] >= 0 AND [HourOfDay] <= 23");
                    table.CheckConstraint("CK_PredictionRecords_Humidity", "[Humidity] >= 0 AND [Humidity] <= 100");
                    table.CheckConstraint("CK_PredictionRecords_Occupancy", "[Occupancy] >= 0");
                    table.CheckConstraint("CK_PredictionRecords_PredictedEnergy", "[PredictedEnergyConsumptionKwh] >= 0");
                    table.ForeignKey(
                        name: "FK_PredictionRecords_Buildings_BuildingId",
                        column: x => x.BuildingId,
                        principalTable: "Buildings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Buildings_Name",
                table: "Buildings",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_EnergyRecords_Timestamp",
                table: "EnergyConsumptionRecords",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "UX_EnergyRecords_Building_Timestamp",
                table: "EnergyConsumptionRecords",
                columns: new[] { "BuildingId", "Timestamp" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ModelTrainingMetrics_TrainedAtUtc",
                table: "ModelTrainingMetrics",
                column: "TrainedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_PredictionRecords_Building_Timestamp",
                table: "PredictionRecords",
                columns: new[] { "BuildingId", "PredictionTimestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_PredictionRecords_CreatedAtUtc",
                table: "PredictionRecords",
                column: "CreatedAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnergyConsumptionRecords");

            migrationBuilder.DropTable(
                name: "ModelTrainingMetrics");

            migrationBuilder.DropTable(
                name: "PredictionRecords");

            migrationBuilder.DropTable(
                name: "Buildings");
        }
    }
}
