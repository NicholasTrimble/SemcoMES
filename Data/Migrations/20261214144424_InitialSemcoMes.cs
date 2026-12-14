using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SemcoMes.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialSemcoMes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AndonAlerts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlantCode = table.Column<string>(type: "TEXT", nullable: false),
                    CellName = table.Column<string>(type: "TEXT", nullable: false),
                    OpCode = table.Column<string>(type: "TEXT", nullable: false),
                    JobNum = table.Column<string>(type: "TEXT", nullable: false),
                    Reason = table.Column<string>(type: "TEXT", nullable: false),
                    Severity = table.Column<int>(type: "INTEGER", nullable: false),
                    IsResolved = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AndonAlerts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Plants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductionLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlantId = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionLines_Plants_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OperationDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductionLineId = table.Column<int>(type: "INTEGER", nullable: false),
                    OpCode = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    SequenceOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    BarTenderTemplateUrl = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationDefinitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperationDefinitions_ProductionLines_ProductionLineId",
                        column: x => x.ProductionLineId,
                        principalTable: "ProductionLines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkCells",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductionLineId = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkCells", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkCells_ProductionLines_ProductionLineId",
                        column: x => x.ProductionLineId,
                        principalTable: "ProductionLines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkInstructionSteps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OperationDefinitionId = table.Column<int>(type: "INTEGER", nullable: false),
                    StepNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Instructions = table.Column<string>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkInstructionSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkInstructionSteps_OperationDefinitions_OperationDefinitionId",
                        column: x => x.OperationDefinitionId,
                        principalTable: "OperationDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    JobNum = table.Column<string>(type: "TEXT", nullable: false),
                    PartNum = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    PlantCode = table.Column<string>(type: "TEXT", nullable: false),
                    AssignedWorkCellId = table.Column<int>(type: "INTEGER", nullable: true),
                    CurrentOperationId = table.Column<int>(type: "INTEGER", nullable: true),
                    CurrentStepNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    IsCompleted = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobOrders_OperationDefinitions_CurrentOperationId",
                        column: x => x.CurrentOperationId,
                        principalTable: "OperationDefinitions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_JobOrders_WorkCells_AssignedWorkCellId",
                        column: x => x.AssignedWorkCellId,
                        principalTable: "WorkCells",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "JobBomItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    JobOrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    TargetOpCode = table.Column<string>(type: "TEXT", nullable: false),
                    ComponentPartNum = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    RequiredQty = table.Column<decimal>(type: "TEXT", nullable: false),
                    Uom = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobBomItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobBomItems_JobOrders_JobOrderId",
                        column: x => x.JobOrderId,
                        principalTable: "JobOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "JobOrders",
                columns: new[] { "Id", "AssignedWorkCellId", "CurrentOperationId", "CurrentStepNumber", "Description", "IsCompleted", "JobNum", "PartNum", "PlantCode", "Quantity" },
                values: new object[,]
                {
                    { 1, null, null, 1, "Datacenter Cooling Unit 900kW", false, "114502-1-1", "DC-AHU-900", "PTJ", 1 },
                    { 2, null, null, 1, "Datacenter Cooling Unit 1200kW", false, "114508-2-1", "DC-AHU-1200", "PTJ", 2 },
                    { 3, null, null, 1, "48-Inch Enthalpy Recovery Wheel", false, "114610-1-1", "SEM-WHEEL-48", "MOR", 4 }
                });

            migrationBuilder.InsertData(
                table: "Plants",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { 1, "PTJ", "Petit Jean" },
                    { 2, "MOR", "Morrilton" }
                });

            migrationBuilder.InsertData(
                table: "JobBomItems",
                columns: new[] { "Id", "ComponentPartNum", "Description", "JobOrderId", "RequiredQty", "TargetOpCode", "Uom" },
                values: new object[,]
                {
                    { 1, "FRM-AL-900", "Extruded Aluminum Base Rail", 1, 4m, "Op100", "EA" },
                    { 2, "ISO-PAD-M12", "Heavy Duty Vibration Isolator", 1, 8m, "Op100", "EA" },
                    { 3, "HARN-480V-B", "Main Power Bus Wiring Harness", 1, 1m, "Op200", "EA" }
                });

            migrationBuilder.InsertData(
                table: "ProductionLines",
                columns: new[] { "Id", "Name", "PlantId" },
                values: new object[,]
                {
                    { 1, "Datacenter Assembly", 1 },
                    { 2, "Main Fabrication Line", 2 }
                });

            migrationBuilder.InsertData(
                table: "OperationDefinitions",
                columns: new[] { "Id", "BarTenderTemplateUrl", "Name", "OpCode", "ProductionLineId", "SequenceOrder" },
                values: new object[,]
                {
                    { 1, "http://bartender-srv/Integration/PTJ_Label/Execute", "Structural Base & Frame", "Op100", 1, 1 },
                    { 2, "http://bartender-srv/Integration/PTJ_Final/Execute", "Electrical & Controls Wiring", "Op200", 1, 2 },
                    { 3, "http://bartender-srv/Integration/MOR_Label/Execute", "Sheet Metal Prep", "Op100", 2, 1 }
                });

            migrationBuilder.InsertData(
                table: "WorkCells",
                columns: new[] { "Id", "Name", "ProductionLineId" },
                values: new object[,]
                {
                    { 1, "Data Center 01", 1 },
                    { 2, "Data Center 02", 1 },
                    { 3, "MOR Stall 01", 2 }
                });

            migrationBuilder.InsertData(
                table: "WorkInstructionSteps",
                columns: new[] { "Id", "ImageUrl", "Instructions", "OperationDefinitionId", "StepNumber", "Title" },
                values: new object[,]
                {
                    { 1, "https://placehold.co/800x400/1e293b/ffffff?text=Step+1:+Base+Frame+Measurement", "Measure diagonal corners of the aluminum base rail. Tolerance must be within +/- 1.5mm.", 1, 1, "Verify Base Frame Squareness" },
                    { 2, "https://placehold.co/800x400/1e293b/ffffff?text=Step+2:+Isolator+Pad+Torque", "Install 8x vibration isolator pads using M12 flange bolts torqued to 45 ft-lbs.", 1, 2, "Mount Isolator Pads" },
                    { 3, "https://placehold.co/800x400/1e293b/ffffff?text=Step+1:+480V+Bus+Routing", "Pull 480V main power harness through conduit port B and terminate at breaker CB1.", 2, 1, "Route Main Bus Harness" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobBomItems_JobOrderId",
                table: "JobBomItems",
                column: "JobOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_JobOrders_AssignedWorkCellId",
                table: "JobOrders",
                column: "AssignedWorkCellId");

            migrationBuilder.CreateIndex(
                name: "IX_JobOrders_CurrentOperationId",
                table: "JobOrders",
                column: "CurrentOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationDefinitions_ProductionLineId",
                table: "OperationDefinitions",
                column: "ProductionLineId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionLines_PlantId",
                table: "ProductionLines",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkCells_ProductionLineId",
                table: "WorkCells",
                column: "ProductionLineId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkInstructionSteps_OperationDefinitionId",
                table: "WorkInstructionSteps",
                column: "OperationDefinitionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AndonAlerts");

            migrationBuilder.DropTable(
                name: "JobBomItems");

            migrationBuilder.DropTable(
                name: "WorkInstructionSteps");

            migrationBuilder.DropTable(
                name: "JobOrders");

            migrationBuilder.DropTable(
                name: "OperationDefinitions");

            migrationBuilder.DropTable(
                name: "WorkCells");

            migrationBuilder.DropTable(
                name: "ProductionLines");

            migrationBuilder.DropTable(
                name: "Plants");
        }
    }
}
