using Serilog;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using ProvaPub.Application.Exceptions;
using ProvaPub.Infrastructure.Repository;
using ProvaPub.Domain.Interfaces.Services;
using ProvaPub.Application.DTOs.RandomNumber;

namespace ProvaPub.Application.Services
{
    public class RandomService : IRandomService
    {
        private readonly TestDbContext _ctx;

        private const int MaxAttempts = 10;
        private const int MaxValueExclusive = 10000;

        public RandomService(TestDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<RandomNumberDto> GetRandom()
        {
            Log.Information("Iniciando geração de número aleatório (até {MaxAttempts} tentativas).", MaxAttempts);

            for (int attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                int number;

                try
                {
                    number = RandomNumberGenerator.GetInt32(0, MaxValueExclusive); 
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Falha ao gerar número aleatório.");
                    throw new ApplicationServiceException("Erro ao gerar número aleatório.", ex);
                }

                try
                {
                    var rows = await _ctx.Database.ExecuteSqlInterpolatedAsync(
                        $@"IF NOT EXISTS (SELECT 1 FROM dbo.Numbers WHERE [Number] = {number}) BEGIN INSERT INTO dbo.Numbers ([Number]) VALUES ({number}); END");

                    if (rows > 0)
                    {
                        Log.Information("Número {Number} inserido com sucesso no banco (tentativa {Attempt}).", number, attempt);

                        var generatedDateOnly = DateOnly.FromDateTime(DateTime.UtcNow);

                        return new RandomNumberDto(number, generatedDateOnly);
                    }

                    Log.Warning("Número {Number} já existe no banco (tentativa {Attempt}). Tentando outro número.", number, attempt);

                    await Task.Delay(GetBackoffDelay(attempt));

                    continue;
                }
                catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                {
                    Log.Warning(sqlEx, "Violação de UNIQUE detectada para número {Number} (tentativa {Attempt}). Retentando.", number, attempt);

                    await Task.Delay(GetBackoffDelay(attempt));

                    continue;
                }
                catch (SqlException sqlEx)
                {
                    Log.Error(sqlEx, "Erro SQL ao tentar persistir número (tentativa {Attempt}).", attempt);

                    throw new ServiceUnavailableException("Erro ao persistir no banco de dados.", sqlEx);
                }
                catch (DbUpdateException dbEx)
                {
                    if (IsUniqueViolation(dbEx))
                    {
                        Log.Warning(dbEx, "Violação de UNIQUE (DbUpdateException) ao inserir número {Number} (tentativa {Attempt}). Retentando.", number, attempt);

                        await Task.Delay(GetBackoffDelay(attempt));

                        continue;
                    }

                    Log.Error(dbEx, "DbUpdateException ao persistir número (tentativa {Attempt}).", attempt);

                    throw new ServiceUnavailableException("Erro ao persistir no banco de dados.", dbEx);
                }
                catch (OperationCanceledException oce)
                {
                    Log.Warning(oce, "Operação cancelada/timeout ao tentar persistir número (tentativa {Attempt}).", attempt);

                    throw new ServiceUnavailableException("Operação cancelada ou timeout durante persistência.", oce);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Erro inesperado ao tentar persistir número (tentativa {Attempt}).", attempt);

                    throw new ApplicationServiceException("Erro inesperado ao gerar número aleatório.", ex);
                }
            }

            var msg = $"Não foi possível gerar um número único após {MaxAttempts} tentativas.";

            Log.Warning(msg);

            throw new CannotGenerateUniqueNumberException(msg);
        }

        private static int GetBackoffDelay(int attempt)
        {
            var baseMs = Math.Min(20 * (1 << Math.Min(attempt - 1, 6)), 1000);
            var jitter = RandomNumberGenerator.GetInt32(0, 100);

            return baseMs + jitter;
        }

        private static bool IsUniqueViolation(DbUpdateException ex)
        {
            return ex.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601);
        }
    }
}
