using Dapper;
using MiniKYC.Api.Common.Errors;
using MiniKYC.Api.Infrastructure.Database;
using MySqlConnector;
using System.Data;

namespace MiniKYC.Api.Features.Onboarding.ProcessDocument;

public sealed class OnboardingPersistence(MySqlConnectionFactory connectionFactory) : IOnboardingPersistence
{
    public async Task<SavedOnboarding> SaveAsync(OnboardingRecord record, CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = await connectionFactory.OpenAsync(cancellationToken);

            var command = new CommandDefinition(
                "sp_register_onboarding",
                new
                {
                    p_email = record.Email,
                    p_full_name = record.FullName,
                    p_document_number = record.DocumentNumber,
                    p_document_type = record.DocumentType,
                    p_ocr_confidence = Math.Round((decimal)record.OcrConfidence * 100, 2)
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);

            return await connection.QuerySingleAsync<SavedOnboarding>(command);
        }
        catch (MySqlException ex)
        {
            throw new DatabaseUnavailableException(ex);
        }
    }
}
