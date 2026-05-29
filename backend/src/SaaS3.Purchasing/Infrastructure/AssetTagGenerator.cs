using Microsoft.EntityFrameworkCore;
using SaaS3.Purchasing.Domain.Entities;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Infrastructure;

public class AssetTagGenerator
{
    private readonly PurchasingDbContext _context;

    public AssetTagGenerator(PurchasingDbContext context) => _context = context;

    public async Task<string> GenerateAsync(CancellationToken ct = default)
    {
        var year = DateTime.UtcNow.Year;

        var sequence = await _context.AssetSequences.FirstOrDefaultAsync(s => s.Year == year, ct);

        if (sequence is null)
        {
            sequence = new AssetSequence { Year = year, CurrentValue = 0 };
            _context.AssetSequences.Add(sequence);
        }

        sequence.CurrentValue++;
        await _context.SaveChangesAsync(ct);

        return $"PAT-{year}-{sequence.CurrentValue:D4}";
    }
}
