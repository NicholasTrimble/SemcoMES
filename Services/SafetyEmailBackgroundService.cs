using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MimeKit;

namespace SemcoMes.Services
{
    public class SafetyEmailBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _config;
        private readonly ILogger<SafetyEmailBackgroundService> _logger;

        public SafetyEmailBackgroundService(
            IServiceScopeFactory scopeFactory,
            IConfiguration config,
            ILogger<SafetyEmailBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _config = config;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                bool enabled = _config.GetValue<bool>("SafetyEmail:Enabled");
                int pollMinutes = Math.Max(1, _config.GetValue<int>("SafetyEmail:PollIntervalMinutes", 5));

                if (enabled)
                {
                    try
                    {
                        await CheckInboxAsync(stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed polling Safety_Incidents.csv from IMAP inbox.");
                    }
                }

                await Task.Delay(TimeSpan.FromMinutes(pollMinutes), stoppingToken);
            }
        }

        public async Task<(int EmailsProcessed, int Inserted, int Updated, List<string> SeenAttachments)> CheckInboxAsync(CancellationToken ct = default)
        {
            string host = _config["SafetyEmail:ImapHost"] ?? "imap.gmail.com";
            int port = _config.GetValue<int>("SafetyEmail:ImapPort", 993);
            bool useSsl = _config.GetValue<bool>("SafetyEmail:UseSsl", true);
            string user = _config["SafetyEmail:Username"] ?? "";
            string pass = _config["SafetyEmail:AppPassword"] ?? "";
            string senderFilter = _config["SafetyEmail:SenderFilter"] ?? "";

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
                throw new InvalidOperationException("SafetyEmail Username or AppPassword is missing in appsettings.json.");

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(20));
            var token = timeoutCts.Token;

            using var client = new ImapClient();
            client.Timeout = 15000;

            await client.ConnectAsync(host, port, useSsl, token);
            await client.AuthenticateAsync(user, pass, token);

            var inbox = client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadWrite, token);

            var query = SearchQuery.NotSeen.And(SearchQuery.DeliveredAfter(DateTime.UtcNow.AddDays(-7)));
            if (!string.IsNullOrWhiteSpace(senderFilter))
                query = query.And(SearchQuery.FromContains(senderFilter));

            var uids = await inbox.SearchAsync(query, token);

            int emailsProcessed = 0, totalInserted = 0, totalUpdated = 0;
            var seenAttachments = new List<string>();

            foreach (var uid in uids.Reverse().Take(25))
            {
                var message = await inbox.GetMessageAsync(uid, token);

                foreach (var attachment in message.Attachments)
                {
                    if (attachment is MimePart part && !string.IsNullOrWhiteSpace(part.FileName))
                    {
                        seenAttachments.Add(part.FileName);

                        if (part.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) &&
                            part.FileName.Contains("safety", StringComparison.OrdinalIgnoreCase))
                        {
                            using var ms = new MemoryStream();
                            await part.Content.DecodeToAsync(ms, token);
                            ms.Position = 0;

                            using var scope = _scopeFactory.CreateScope();
                            var safetyService = scope.ServiceProvider.GetRequiredService<SafetySyncService>();
                            var (inserted, updated) = await safetyService.ImportCsvStreamAsync(ms);

                            emailsProcessed++;
                            totalInserted += inserted;
                            totalUpdated += updated;

                            _logger.LogInformation(
                                "Imported {FileName} from email ({Inserted} inserted, {Updated} updated).",
                                part.FileName, inserted, updated);

                            await inbox.AddFlagsAsync(uid, MessageFlags.Seen, true, token);
                        }
                    }
                }
            }

            await client.DisconnectAsync(true, token);
            return (emailsProcessed, totalInserted, totalUpdated, seenAttachments);
        }
    }
}