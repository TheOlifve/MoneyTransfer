using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProcessingService.Application.Interfaces;
using ProcessingService.Domain.Entities;

namespace ProcessingService.Infrastructure.Persistence.Repositories;

public class ProcessingRepository : IProcessingRepository
{
    private readonly ApplicationDbContext _context;

    public ProcessingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(ProcessingEntity processing, CancellationToken ct)
    {
        if (await _context.Transfers.AnyAsync(x => x.TransferId == processing.TransferId, ct))
            return;

        _context.Transfers.Add(processing);

        try
        {
            await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "PK_Transfers" })
        {
            _context.Entry(processing).State = EntityState.Detached;
        }
    }
}
