using System.ComponentModel.DataAnnotations;

namespace SemcoMes.Models
{
    public enum AndonSeverity { None = 0, Warning = 1, CriticalStop = 2 }

    public class Plant
    {
        public int Id { get; set; }
        [Required] public string Code { get; set; } = string.Empty; // "PTJ" or "MOR"
        [Required] public string Name { get; set; } = string.Empty; // "Petit Jean" or "Morrilton"
        public List<ProductionLine> Lines { get; set; } = new();
    }

    public class ProductionLine
    {
        public int Id { get; set; }
        public int PlantId { get; set; }
        public Plant? Plant { get; set; }
        [Required] public string Name { get; set; } = string.Empty; // e.g., "Datacenter Assembly"
        public List<WorkCell> Cells { get; set; } = new();
        public List<OperationDefinition> Operations { get; set; } = new();
    }

    public class WorkCell // Stalls or Data Centers (e.g., "Data Center 01", "Stall 2")
    {
        public int Id { get; set; }
        public int ProductionLineId { get; set; }
        public ProductionLine? ProductionLine { get; set; }
        [Required] public string Name { get; set; } = string.Empty;
    }

    public class OperationDefinition
    {
        public int Id { get; set; }
        public int ProductionLineId { get; set; }
        public ProductionLine? ProductionLine { get; set; }
        [Required] public string OpCode { get; set; } = string.Empty; // e.g., "Op100", "Op200"
        [Required] public string Name { get; set; } = string.Empty;   // e.g., "Frame & Base Assembly"
        public int SequenceOrder { get; set; }                         // Admin-controlled order (1, 2, 3...)
        public string? BarTenderTemplateUrl { get; set; }              // Direct BarTender integration URL
        public List<WorkInstructionStep> Steps { get; set; } = new();
    }

    public class WorkInstructionStep
    {
        public int Id { get; set; }
        public int OperationDefinitionId { get; set; }
        public OperationDefinition? OperationDefinition { get; set; }
        public int StepNumber { get; set; }
        [Required] public string Title { get; set; } = string.Empty;
        [Required] public string Instructions { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
    }

    public class JobOrder // Fed from Mevisio_Jobs / Mevisio_JobsMOR
    {
        public int Id { get; set; }
        [Required] public string JobNum { get; set; } = string.Empty;        // JobHead_JobNum
        public string? RevisionNum { get; set; }                              // JobHead_RevisionNum
        [Required] public string PartNum { get; set; } = string.Empty;       // JobHead_PartNum
        public string Description { get; set; } = string.Empty;               // JobHead_PartDescription
        public decimal Quantity { get; set; }                                 // JobHead_ProdQty
        public string? UnitTag { get; set; }                                  // OrderRel_UnitTag_c
        public DateTime? DueDate { get; set; }                                // JobHead_DueDate
        public string? SchedCode { get; set; }                                // JobHead_SchedCode
        public string? SchedPriority { get; set; }                            // JobHead_SchedPriority
        public string PlantCode { get; set; } = string.Empty;                 // "PTJ" or "MOR"

        // Current Routing State (Null until Supervisor dispatches it)
        public int? AssignedWorkCellId { get; set; }
        public WorkCell? AssignedWorkCell { get; set; }
        public int? CurrentOperationId { get; set; }
        public OperationDefinition? CurrentOperation { get; set; }
        public int CurrentStepNumber { get; set; } = 1;
        public bool IsCompleted { get; set; }

        public List<JobBomItem> BomItems { get; set; } = new();
    }

    public class JobBomItem // Fed from Mevisio_JobMtl
    {
        public int Id { get; set; }
        public int JobOrderId { get; set; }
        public JobOrder? JobOrder { get; set; }
        public int RelatedOperationSeq { get; set; }                          // JobMtl_RelatedOperation
        [Required] public string TargetOpCode { get; set; } = string.Empty;   // Resolved from JobOper_OpCode
        public int AssemblySeq { get; set; }                                  // JobMtl_AssemblySeq
        public string? AssemblyPartNum { get; set; }                          // JobAsmbl_PartNum
        public int MtlSeq { get; set; }                                       // JobMtl_MtlSeq
        [Required] public string ComponentPartNum { get; set; } = string.Empty; // JobMtl_PartNum
        public string Description { get; set; } = string.Empty;               // JobMtl_Description
        public decimal RequiredQty { get; set; }                              // JobMtl_RequiredQty
        public string Uom { get; set; } = "EA";
    }

    public class AndonAlert
    {
        public int Id { get; set; }
        public string PlantCode { get; set; } = string.Empty;
        public string CellName { get; set; } = string.Empty;
        public string OpCode { get; set; } = string.Empty;
        public string JobNum { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty; // Initial operator trigger note
        public string? ResolutionReason { get; set; }      // Supervisor logged root cause / action taken
        public string? ResolvedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ResolvedAt { get; set; }
        public bool IsResolved { get; set; } = false;
    }

    public class SafetyIncident
    {
        public int Id { get; set; }
        public int IncidentNumber { get; set; }
        public DateTime DateOccurred { get; set; }
        public string PlantCode { get; set; } = string.Empty;      // PTJ, MOR, ROA, COL
        public string Shift { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string AreaLocation { get; set; } = string.Empty;
        public string CausedBy { get; set; } = string.Empty;
        public string IncidentCategory { get; set; } = string.Empty; // Injury vs P.A.I.N/Near Miss
        public string Severity { get; set; } = string.Empty;         // Recordable, LTI, First Aid, Near Miss, PAIN Form
        public string InjuryType { get; set; } = string.Empty;
        public string BodyPart { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string RootCause { get; set; } = string.Empty;
        public DateTime? LostTimeDate { get; set; }
        public DateTime ImportedAt { get; set; } = DateTime.UtcNow;
    }


}