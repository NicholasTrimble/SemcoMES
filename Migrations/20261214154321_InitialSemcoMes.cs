using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SemcoMes.Migrations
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
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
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
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    RevisionNum = table.Column<string>(type: "TEXT", nullable: true),
                    PartNum = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Quantity = table.Column<decimal>(type: "TEXT", nullable: false),
                    UnitTag = table.Column<string>(type: "TEXT", nullable: true),
                    DueDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    SchedCode = table.Column<string>(type: "TEXT", nullable: true),
                    SchedPriority = table.Column<string>(type: "TEXT", nullable: true),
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
                    RelatedOperationSeq = table.Column<int>(type: "INTEGER", nullable: false),
                    TargetOpCode = table.Column<string>(type: "TEXT", nullable: false),
                    AssemblySeq = table.Column<int>(type: "INTEGER", nullable: false),
                    AssemblyPartNum = table.Column<string>(type: "TEXT", nullable: true),
                    MtlSeq = table.Column<int>(type: "INTEGER", nullable: false),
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
                columns: new[] { "Id", "AssignedWorkCellId", "CurrentOperationId", "CurrentStepNumber", "Description", "DueDate", "IsCompleted", "JobNum", "PartNum", "PlantCode", "Quantity", "RevisionNum", "SchedCode", "SchedPriority", "UnitTag" },
                values: new object[,]
                {
                    { 1, null, null, 1, "Datacenter Cooling Unit 900kW", null, false, "114502-1-1", "DC-AHU-900", "PTJ", 1m, null, null, null, null },
                    { 2, null, null, 1, "Datacenter Cooling Unit 1200kW", null, false, "114508-2-1", "DC-AHU-1200", "PTJ", 2m, null, null, null, null },
                    { 3, null, null, 1, "48-Inch Enthalpy Recovery Wheel", null, false, "114610-1-1", "SEM-WHEEL-48", "MOR", 4m, null, null, null, null }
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
                columns: new[] { "Id", "AssemblyPartNum", "AssemblySeq", "ComponentPartNum", "Description", "JobOrderId", "MtlSeq", "RelatedOperationSeq", "RequiredQty", "TargetOpCode", "Uom" },
                values: new object[,]
                {
                    { 1, null, 0, "FRM-AL-900", "Extruded Aluminum Base Rail", 1, 0, 0, 4m, "Op100", "EA" },
                    { 2, null, 0, "ISO-PAD-M12", "Heavy Duty Vibration Isolator", 1, 0, 0, 8m, "Op100", "EA" },
                    { 3, null, 0, "HARN-480V-B", "Main Power Bus Wiring Harness", 1, 0, 0, 1m, "Op200", "EA" }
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
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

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
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "JobBomItems");

            migrationBuilder.DropTable(
                name: "WorkInstructionSteps");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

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
