using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Unphu.Votaciones.Data;
using Unphu.Votaciones.Services;

namespace Unphu.Votaciones.Services
{
    public class OutboxEmailWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<OutboxEmailWorker> _logger;

        public OutboxEmailWorker(IServiceScopeFactory scopeFactory, ILogger<OutboxEmailWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<VotingDbContext>();
                    var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

                    var pendientes = await db.OutboxCorreos
                        .Where(o => o.Estado == "PENDIENTE")
                        .OrderBy(o => o.CreadoUtc)
                        .Take(10)
                        .ToListAsync(stoppingToken);

                    if (pendientes.Count > 0)
                    {
                        foreach (var item in pendientes)
                        {
                            try
                            {
                                await emailSender.SendAsync(item.ParaCorreo, item.Asunto, item.Cuerpo);
                                item.Estado = "ENVIADO";
                                item.EnviadoUtc = DateTime.UtcNow;
                                item.Error = null;
                            }
                            catch (Exception ex)
                            {
                                item.Intentos++;
                                item.Error = ex.Message;
                                item.Estado = item.Intentos >= 3 ? "ERROR" : "PENDIENTE";
                                _logger.LogError(ex, "Error enviando correo {Id}", item.NotificacionId);
                            }
                        }

                        await db.SaveChangesAsync(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error general en OutboxEmailWorker");
                }

                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}
