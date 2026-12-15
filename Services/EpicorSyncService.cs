using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SemcoMes.Data;
using SemcoMes.Models;

namespace SemcoMes.Services
{
    public class EpicorBaqEnvelope<T>
    {
        [JsonPropertyName("value")]
        public List<T> Value { get; set; } = new();
    }

    public class EpicorJobDto
    {
        public string JobHead_JobNum { get; set; } = string.Empty;
        public string? JobHead_RevisionNum { get; set; }
        public string JobHead_PartNum { get; set; } = string.Empty;
        public string? JobHead_PartDescription { get; set; }
        public decimal JobHead_ProdQty { get; set; }
        public string? OrderRel_UnitTag_c { get; set; }
        public DateTime? JobHead_DueDate { get; set; }
        public string? JobHead_SchedCode { get; set; }
        public int? JobHead_SchedPriority { get; set; }
        public string? JobHead_Plant { get; set; }
    }

    public class EpicorJobOperDto
    {
        public string JobOper_JobNum { get; set; } = string.Empty;
        public string JobOper_OpCode { get; set; } = string.Empty;
        public string? JobOper_OpDesc { get; set; }
        public int JobOper_OprSeq { get; set; }
    }

    public class EpicorJobMtlDto
    {
        public string JobMtl_JobNum { get; set; } = string.Empty;
        public int JobMtl_RelatedOperation { get; set; }
        public int JobMtl_AssemblySeq { get; set; }
        public string? JobAsmbl_PartNum { get; set; }
        public int JobMtl_MtlSeq { get; set; }
        public decimal JobMtl_RequiredQty { get; set; }
        public string JobMtl_PartNum { get; set; } = string.Empty;
        public string? JobMtl_Description { get; set; }
    }

    public class EpicorActiveCycleDto
    {
        public bool LaborDtl_ActiveTrans { get; set; }
        public string? LaborDtl_OpCode { get; set; }
        public string? LaborDtl_JobNum { get; set; }
        public string? LaborDtl_EmployeeNum { get; set; }
        public decimal Calculated_ActiveMinutes { get; set; }
        public int? LaborDtl_ClockInMInute { get; set; }
    }

    public class ActiveCycleSlotViewModel
    {
        public string Operation { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string JobNum { get; set; } = string.Empty;
        public string OperationJob { get; set; } = string.Empty;
        public string EmployeeNum { get; set; } = string.Empty;
        public int ActiveMinutes { get; set; }
        public int OperationOrder { get; set; }
        public bool HasActiveJob => !string.IsNullOrEmpty(JobNum);
    }

    public class EpicorSyncService
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _config;

        private static readonly JsonSerializerOptions _jsonOpts = new()
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };

        public EpicorSyncService(ApplicationDbContext db, IHttpClientFactory httpFactory, IConfiguration config)
        {
            _db = db;
            _httpFactory = httpFactory;
            _config = config;
        }

        private HttpClient CreateEpicorClient()
        {
            var client = _httpFactory.CreateClient();
            var baseUrl = _config["Epicor:BaseUrl"] ?? "https://centralusdtapp20.epicorsaas.com/SaaS708/api/v1/BaqSvc/";
            client.BaseAddress = new Uri(baseUrl.EndsWith("/") ? baseUrl : baseUrl + "/");

            var user = _config["Epicor:Username"] ?? "";
            var pass = _config["Epicor:Password"] ?? "";
            var authToken = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{user}:{pass}"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authToken);

            return client;
        }

        // Fetches active cycles from Epicor for PTJ plant and returns a list of slots with job/employee info
        public async Task<List<ActiveCycleSlotViewModel>> FetchPtjActiveCyclesAsync()
        {
            var opCatalog = new (string Op, int Order, string Desc)[]
            {
                ("OP100", 100, "BASE/FRAME"),
                ("OP200", 200, "PANELS/ELCAB"),
                ("OP300", 300, "FAN WALL"),
                ("OP350", 350, "CONDUIT/SENSOR"),
                ("OP400", 400, "UNIT WIRING"),
                ("OP450", 450, "ELCAB WIRING"),
                ("OP500", 500, "ROOF/FILTER"),
                ("OP800", 800, "TESTING/QUALITY CHECKS"),
                ("OP900", 900, "SHIPPING")
            };

            var validOps = opCatalog.ToDictionary(x => x.Op, x => x);

            using var client = CreateEpicorClient();
            var response = await client.GetAsync("Active_Cycle");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var envelope = JsonSerializer.Deserialize<EpicorBaqEnvelope<EpicorActiveCycleDto>>(json, _jsonOpts);
            var rows = envelope?.Value ?? new List<EpicorActiveCycleDto>();

            // Keep FIRST active employee clock-in per operation (lowest ClockInMInute)
            var earliestByOp = new Dictionary<string, (EpicorActiveCycleDto Row, int ClockInMin)>();

            foreach (var item in rows)
            {
                if (!item.LaborDtl_ActiveTrans) continue;

                var op = (item.LaborDtl_OpCode ?? "").Trim().ToUpper();
                if (op == "OP550") op = "OP450"; // Rename Epicor OP550 -> OP450

                if (!validOps.ContainsKey(op)) continue;

                int clockInMin = item.LaborDtl_ClockInMInute ?? int.MaxValue;

                if (!earliestByOp.TryGetValue(op, out var existing) || clockInMin < existing.ClockInMin)
                {
                    earliestByOp[op] = (item, clockInMin);
                }
            }

            return opCatalog.Select(slot =>
            {
                if (earliestByOp.TryGetValue(slot.Op, out var match))
                {
                    var jobNum = (match.Row.LaborDtl_JobNum ?? "").Trim();
                    return new ActiveCycleSlotViewModel
                    {
                        Operation = slot.Op,
                        Description = slot.Desc,
                        JobNum = jobNum,
                        OperationJob = $"{slot.Op}:{jobNum}",
                        EmployeeNum = (match.Row.LaborDtl_EmployeeNum ?? "").Trim(),
                        ActiveMinutes = (int)Math.Round(match.Row.Calculated_ActiveMinutes),
                        OperationOrder = slot.Order
                    };
                }

                return new ActiveCycleSlotViewModel
                {
                    Operation = slot.Op,
                    Description = slot.Desc,
                    JobNum = "",
                    OperationJob = $"{slot.Op}:NO ACTIVE JOB",
                    EmployeeNum = "",
                    ActiveMinutes = 0,
                    OperationOrder = slot.Order
                };
            }).ToList();
        }

        // Step 1: Pulls open jobs for PTJ (Mevisio_Jobs) or MOR (Mevisio_JobsMOR)
        public async Task<int> SyncOpenJobsAsync(string plantCode)
        {
            plantCode = plantCode.ToUpper();
            string endpoint = plantCode == "MOR" ? "Mevisio_JobsMOR" : "Mevisio_Jobs";

            using var client = CreateEpicorClient();
            var response = await client.GetAsync(endpoint);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var envelope = JsonSerializer.Deserialize<EpicorBaqEnvelope<EpicorJobDto>>(json, _jsonOpts);
            if (envelope?.Value == null) return 0;

            int count = 0;
            foreach (var row in envelope.Value)
            {
                if (string.IsNullOrWhiteSpace(row.JobHead_JobNum)) continue;

                var existing = await _db.JobOrders.FirstOrDefaultAsync(j => j.JobNum == row.JobHead_JobNum);
                if (existing == null)
                {
                    _db.JobOrders.Add(new JobOrder
                    {
                        JobNum = row.JobHead_JobNum,
                        RevisionNum = row.JobHead_RevisionNum,
                        PartNum = row.JobHead_PartNum,
                        Description = row.JobHead_PartDescription ?? "",
                        Quantity = row.JobHead_ProdQty,
                        UnitTag = row.OrderRel_UnitTag_c,
                        DueDate = row.JobHead_DueDate,
                        SchedCode = row.JobHead_SchedCode,
                        SchedPriority = row.JobHead_SchedPriority?.ToString(),
                        PlantCode = plantCode
                    });
                }
                else
                {
                    // Update ERP metadata without overwriting active station/step progress
                    existing.RevisionNum = row.JobHead_RevisionNum;
                    existing.PartNum = row.JobHead_PartNum;
                    existing.Description = row.JobHead_PartDescription ?? "";
                    existing.Quantity = row.JobHead_ProdQty;
                    existing.UnitTag = row.OrderRel_UnitTag_c;
                    existing.DueDate = row.JobHead_DueDate;
                    existing.SchedCode = row.JobHead_SchedCode;
                    existing.SchedPriority = row.JobHead_SchedPriority?.ToString();
                }
                count++;
            }

            await _db.SaveChangesAsync();
            return count;
        }

        // Step 2: Called when a Supervisor imports/dispatches a job — fetches Operations & BOMs for ONLY that job
        public async Task HydrateJobOperationsAndBomAsync(int jobId)
        {
            var job = await _db.JobOrders.Include(j => j.BomItems).FirstOrDefaultAsync(j => j.Id == jobId);
            if (job == null) return;

            using var client = CreateEpicorClient();
            var encodedJob = Uri.EscapeDataString(job.JobNum);

            // 1. Fetch Epicor Operations to map OprSeq (10, 20...) -> OpCode (Op100, Op200...)
            var oprJson = await client.GetStringAsync($"Mevisio_JobOpr?JobNum={encodedJob}");
            var oprEnvelope = JsonSerializer.Deserialize<EpicorBaqEnvelope<EpicorJobOperDto>>(oprJson, _jsonOpts);
            var oprSeqToOpCode = oprEnvelope?.Value
                .GroupBy(o => o.JobOper_OprSeq)
                .ToDictionary(g => g.Key, g => g.First().JobOper_OpCode) ?? new Dictionary<int, string>();

            // 2. Fetch Epicor BOM Materials for this specific job
            var bomJson = await client.GetStringAsync($"Mevisio_JobMtl?JobNum={encodedJob}");
            var bomEnvelope = JsonSerializer.Deserialize<EpicorBaqEnvelope<EpicorJobMtlDto>>(bomJson, _jsonOpts);

            if (bomEnvelope?.Value != null)
            {
                // Replace existing BOM items for this job with fresh Epicor data
                _db.JobBomItems.RemoveRange(job.BomItems);

                foreach (var mtl in bomEnvelope.Value)
                {
                    oprSeqToOpCode.TryGetValue(mtl.JobMtl_RelatedOperation, out var resolvedOpCode);

                    _db.JobBomItems.Add(new JobBomItem
                    {
                        JobOrderId = job.Id,
                        RelatedOperationSeq = mtl.JobMtl_RelatedOperation,
                        TargetOpCode = resolvedOpCode ?? $"Seq-{mtl.JobMtl_RelatedOperation}",
                        AssemblySeq = mtl.JobMtl_AssemblySeq,
                        AssemblyPartNum = mtl.JobAsmbl_PartNum,
                        MtlSeq = mtl.JobMtl_MtlSeq,
                        ComponentPartNum = mtl.JobMtl_PartNum,
                        Description = mtl.JobMtl_Description ?? "",
                        RequiredQty = mtl.JobMtl_RequiredQty
                    });
                }
            }

            await _db.SaveChangesAsync();
        }

        // Fetches live Epicor jobs in memory without writing to SQLite
        public async Task<List<EpicorJobDto>> FetchAvailableEpicorJobsAsync(string plantCode)
        {
            plantCode = plantCode.ToUpper();
            string endpoint = plantCode == "MOR" ? "Mevisio_JobsMOR" : "Mevisio_Jobs";

            using var client = CreateEpicorClient();
            var response = await client.GetAsync(endpoint);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var envelope = JsonSerializer.Deserialize<EpicorBaqEnvelope<EpicorJobDto>>(json, _jsonOpts);
            var allEpicorJobs = envelope?.Value ?? new List<EpicorJobDto>();

            // Exclude jobs already imported into SQLite
            var existingJobNums = await _db.JobOrders
                .Where(j => j.PlantCode == plantCode)
                .Select(j => j.JobNum)
                .ToHashSetAsync();

            return allEpicorJobs
                .Where(j => !string.IsNullOrWhiteSpace(j.JobHead_JobNum) && !existingJobNums.Contains(j.JobHead_JobNum))
                .OrderBy(j => j.JobHead_DueDate)
                .ToList();
        }

        // Saves an already-fetched EpicorJobDto directly into SQLite and hydrates its Operations & BOMs
        public async Task<bool> ImportJobFromDtoAsync(string plantCode, EpicorJobDto dto)
        {
            plantCode = plantCode.ToUpper();
            if (string.IsNullOrWhiteSpace(dto.JobHead_JobNum)) return false;
            if (await _db.JobOrders.AnyAsync(j => j.JobNum == dto.JobHead_JobNum)) return false;

            var newJob = new JobOrder
            {
                JobNum = dto.JobHead_JobNum,
                RevisionNum = dto.JobHead_RevisionNum,
                PartNum = dto.JobHead_PartNum,
                Description = dto.JobHead_PartDescription ?? "",
                Quantity = dto.JobHead_ProdQty,
                UnitTag = dto.OrderRel_UnitTag_c,
                DueDate = dto.JobHead_DueDate,
                SchedCode = dto.JobHead_SchedCode,
                SchedPriority = dto.JobHead_SchedPriority?.ToString(),
                PlantCode = plantCode
            };

            _db.JobOrders.Add(newJob);
            await _db.SaveChangesAsync();

            // Immediately pull Mevisio_JobOpr & Mevisio_JobMtl for this specific job
            try
            {
                await HydrateJobOperationsAndBomAsync(newJob.Id);
            }
            catch
            {
                // Keep the imported job in Supervisor Queue even if BOM/Opr hydration has a transient issue
            }

            return true;
        }
    }
}