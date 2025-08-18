using Serilog;
using ProvaPub.Domain.Interfaces.Time;

namespace ProvaPub.Application.Services.Time
{
    public class LocalTimeService : ILocalTimeService
    {
        public DateTime ConvertUtcToBrazilTime(DateTime utcDateTime)
        {
            if (utcDateTime.Kind == DateTimeKind.Unspecified)
                utcDateTime = DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);

            try
            {
                TimeZoneInfo tz = null!;

                try
                {
                    tz = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
                }
                catch (Exception exIana)
                {
                    Log.Warning(exIana, "Time zone IANA 'America/Sao_Paulo' não encontrada — tentando fallback Windows.");

                    try
                    {
                        tz = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
                    }
                    catch (Exception exWindows)
                    {
                        Log.Warning(exWindows, "Time zone Windows 'E. South America Standard Time' também não encontrada.");
                        tz = null!;
                    }
                }

                if (tz != null)
                {
                    try
                    {
                        return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, tz);
                    }
                    catch (Exception exConvert)
                    {
                        Log.Error(exConvert, "Falha ao converter UTC para fuso '{TimeZoneId}'. Aplicando fallback UTC-3.", tz.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Erro inesperado ao tentar obter/usar TimeZoneInfo. Aplicando fallback UTC-3.");
            }

            Log.Warning("Retornando horário com fallback UTC-3 para data {UtcDateTime}.", utcDateTime);
            return utcDateTime.AddHours(-3);
        }
    }
}
