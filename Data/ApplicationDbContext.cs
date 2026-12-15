using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SemcoMes.Models;

namespace SemcoMes.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Plant> Plants => Set<Plant>();
        public DbSet<ProductionLine> ProductionLines => Set<ProductionLine>();
        public DbSet<WorkCell> WorkCells => Set<WorkCell>();
        public DbSet<OperationDefinition> OperationDefinitions => Set<OperationDefinition>();
        public DbSet<WorkInstructionStep> WorkInstructionSteps => Set<WorkInstructionStep>();
        public DbSet<JobOrder> JobOrders => Set<JobOrder>();
        public DbSet<JobBomItem> JobBomItems => Set<JobBomItem>();
        public DbSet<AndonAlert> AndonAlerts => Set<AndonAlert>();
        public DbSet<SafetyIncident> SafetyIncidents => Set<SafetyIncident>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Seed Plants
            builder.Entity<Plant>().HasData(
                new Plant { Id = 1, Code = "PTJ", Name = "Petit Jean" },
                new Plant { Id = 2, Code = "MOR", Name = "Morrilton" }
            );

            // Seed Lines
            builder.Entity<ProductionLine>().HasData(
                new ProductionLine { Id = 1, PlantId = 1, Name = "Datacenter Assembly" },
                new ProductionLine { Id = 2, PlantId = 2, Name = "Main Fabrication Line" }
            );

            // Seed Cells / Stalls
            builder.Entity<WorkCell>().HasData(
                new WorkCell { Id = 1, ProductionLineId = 1, Name = "Data Center 01" },
                new WorkCell { Id = 2, ProductionLineId = 1, Name = "Data Center 02" },
                new WorkCell { Id = 3, ProductionLineId = 2, Name = "MOR Stall 01" }
            );

            // Seed Operations (Admin SequenceOrder controls handoff)
            builder.Entity<OperationDefinition>().HasData(
                new OperationDefinition { Id = 1, ProductionLineId = 1, OpCode = "Op100", Name = "Structural Base & Frame", SequenceOrder = 1, BarTenderTemplateUrl = "http://bartender-srv/Integration/PTJ_Label/Execute" },
                new OperationDefinition { Id = 2, ProductionLineId = 1, OpCode = "Op200", Name = "Electrical & Controls Wiring", SequenceOrder = 2, BarTenderTemplateUrl = "http://bartender-srv/Integration/PTJ_Final/Execute" },
                new OperationDefinition { Id = 3, ProductionLineId = 2, OpCode = "Op100", Name = "Sheet Metal Prep", SequenceOrder = 1, BarTenderTemplateUrl = "http://bartender-srv/Integration/MOR_Label/Execute" }
            );

            // Seed Work Instruction Steps
            builder.Entity<WorkInstructionStep>().HasData(
                new WorkInstructionStep { Id = 1, OperationDefinitionId = 1, StepNumber = 1, Title = "Verify Base Frame Squareness", Instructions = "Measure diagonal corners of the aluminum base rail. Tolerance must be within +/- 1.5mm.", ImageUrl = "https://placehold.co/800x400/1e293b/ffffff?text=Step+1:+Base+Frame+Measurement" },
                new WorkInstructionStep { Id = 2, OperationDefinitionId = 1, StepNumber = 2, Title = "Mount Isolator Pads", Instructions = "Install 8x vibration isolator pads using M12 flange bolts torqued to 45 ft-lbs.", ImageUrl = "https://placehold.co/800x400/1e293b/ffffff?text=Step+2:+Isolator+Pad+Torque" },
                new WorkInstructionStep { Id = 3, OperationDefinitionId = 2, StepNumber = 1, Title = "Route Main Bus Harness", Instructions = "Pull 480V main power harness through conduit port B and terminate at breaker CB1.", ImageUrl = "https://placehold.co/800x400/1e293b/ffffff?text=Step+1:+480V+Bus+Routing" }
            );

            // Seed Unassigned Epicor BAQ Jobs
            builder.Entity<JobOrder>().HasData(
                new JobOrder { Id = 1, JobNum = "114502-1-1", PartNum = "DC-AHU-900", Description = "Datacenter Cooling Unit 900kW", Quantity = 1, PlantCode = "PTJ" },
                new JobOrder { Id = 2, JobNum = "114508-2-1", PartNum = "DC-AHU-1200", Description = "Datacenter Cooling Unit 1200kW", Quantity = 2, PlantCode = "PTJ" },
                new JobOrder { Id = 3, JobNum = "114610-1-1", PartNum = "SEM-WHEEL-48", Description = "48-Inch Enthalpy Recovery Wheel", Quantity = 4, PlantCode = "MOR" }
            );

            // Seed BOM Items tied to specific Operations
            builder.Entity<JobBomItem>().HasData(
                new JobBomItem { Id = 1, JobOrderId = 1, TargetOpCode = "Op100", ComponentPartNum = "FRM-AL-900", Description = "Extruded Aluminum Base Rail", RequiredQty = 4, Uom = "EA" },
                new JobBomItem { Id = 2, JobOrderId = 1, TargetOpCode = "Op100", ComponentPartNum = "ISO-PAD-M12", Description = "Heavy Duty Vibration Isolator", RequiredQty = 8, Uom = "EA" },
                new JobBomItem { Id = 3, JobOrderId = 1, TargetOpCode = "Op200", ComponentPartNum = "HARN-480V-B", Description = "Main Power Bus Wiring Harness", RequiredQty = 1, Uom = "EA" }
            );
        }
    }
}