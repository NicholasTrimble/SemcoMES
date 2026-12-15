using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SemcoMes.Data;
using SemcoMes.Models;

namespace SemcoMes.Services
{
    public class SafetySyncService
    {
        private readonly ApplicationDbContext _db;

        public SafetySyncService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<(int Inserted, int Updated)> ImportCsvStreamAsync(Stream csvStream)
        {
            using var reader = new StreamReader(csvStream, Encoding.UTF8);
            var content = await reader.ReadToEndAsync();
            var rows = ParseCsv(content);
            if (rows.Count < 2) return (0, 0);

            var headers = rows[0];
            int Col(string name) => headers.FindIndex(h => h.Equals(name, StringComparison.OrdinalIgnoreCase));

            int idxNum = Col("Incident_x0020_Number");
            int idxDate = Col("field_1");
            int idxType = Col("IncidentType");
            int idxPlant = Col("field_2");
            int idxShift = Col("field_3");
            int idxEmp = Col("field_4");
            int idxDept = Col("field_5");
            int idxLoc = Col("field_6");
            int idxCause = Col("field_7");
            int idxSev = Col("field_8");
            int idxInj = Col("field_9");
            int idxPart = Col("field_10");
            int idxDesc = Col("field_11");
            int idxRootCat = Col("field_18");
            int idxRootNotes = Col("RootCauseNotes");
            int idxLostDate = Col("Lost_x0020_Time_x0020_Date");

            if (idxNum < 0 || idxDate < 0)
                throw new InvalidOperationException("CSV is missing required SharePoint columns (Incident_x0020_Number / field_1).");

            var existingMap = await _db.SafetyIncidents.ToDictionaryAsync(x => x.IncidentNumber);
            int inserted = 0, updated = 0;

            for (int r = 1; r < rows.Count; r++)
            {
                var row = rows[r];
                string Get(int idx) => (idx >= 0 && idx < row.Count) ? row[idx].Trim() : "";

                if (!int.TryParse(Get(idxNum), out int incNum)) continue;
                if (!DateTime.TryParse(Get(idxDate), out DateTime dateOcc)) continue;

                string plant = ExtractSpValue(Get(idxPlant)).ToUpper();
                string severity = ExtractSpValue(Get(idxSev));
                string rootCat = ExtractSpValue(Get(idxRootCat));
                string rootNotes = Get(idxRootNotes);
                string combinedRoot = string.IsNullOrWhiteSpace(rootNotes)
                    ? rootCat
                    : (string.IsNullOrWhiteSpace(rootCat) ? rootNotes : $"{rootCat}: {rootNotes}");

                DateTime? lostTimeDt = DateTime.TryParse(Get(idxLostDate), out var ltd) ? ltd : null;

                if (!existingMap.TryGetValue(incNum, out var entity))
                {
                    entity = new SafetyIncident { IncidentNumber = incNum };
                    _db.SafetyIncidents.Add(entity);
                    existingMap[incNum] = entity;
                    inserted++;
                }
                else
                {
                    updated++;
                }

                entity.DateOccurred = DateTime.SpecifyKind(dateOcc.Date, DateTimeKind.Utc);
                entity.PlantCode = plant;
                entity.Shift = ExtractSpValue(Get(idxShift));
                entity.EmployeeName = Get(idxEmp);
                entity.Department = ExtractSpValue(Get(idxDept));
                entity.AreaLocation = ExtractSpValue(Get(idxLoc));
                entity.CausedBy = Get(idxCause);
                entity.IncidentCategory = ExtractSpValue(Get(idxType));
                entity.Severity = severity;
                entity.InjuryType = ExtractSpValue(Get(idxInj));
                entity.BodyPart = ExtractSpValue(Get(idxPart));
                entity.Description = Get(idxDesc);
                entity.RootCause = combinedRoot;
                entity.LostTimeDate = lostTimeDt;
                entity.ImportedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();
            return (inserted, updated);
        }

        private static string ExtractSpValue(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "";
            if (raw.StartsWith("{") && raw.Contains("\"Value\""))
            {
                try
                {
                    using var doc = JsonDocument.Parse(raw);
                    if (doc.RootElement.TryGetProperty("Value", out var valProp))
                        return valProp.GetString()?.Trim() ?? "";
                }
                catch { }
            }
            return raw.Trim();
        }

        private static List<List<string>> ParseCsv(string text)
        {
            var result = new List<List<string>>();
            var row = new List<string>();
            var field = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            field.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        field.Append(c);
                    }
                }
                else
                {
                    if (c == '"') inQuotes = true;
                    else if (c == ',') { row.Add(field.ToString()); field.Clear(); }
                    else if (c == '\r') { }
                    else if (c == '\n')
                    {
                        row.Add(field.ToString());
                        field.Clear();
                        if (row.Any(x => !string.IsNullOrWhiteSpace(x))) result.Add(row);
                        row = new List<string>();
                    }
                    else field.Append(c);
                }
            }

            if (field.Length > 0 || row.Count > 0)
            {
                row.Add(field.ToString());
                if (row.Any(x => !string.IsNullOrWhiteSpace(x))) result.Add(row);
            }

            return result;
        }
    }
}