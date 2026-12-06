using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MusicJam.Studio.Infrastructure.Data;
using MusicJam.Studio.Models.Agreements;

namespace MusicJam.Studio.Infrustructure.Data.Seeders;

public static class AgreementSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceNames = assembly.GetManifestResourceNames();

        var activeAgreements = await db.Agreements
            .Where(a => a.IsActive)
            .ToDictionaryAsync(a => a.Type);

        foreach (var type in Enum.GetValues<AgreementType>())
        {
            var suffix = $"{type}.txt";
            var resourceName = resourceNames
                .FirstOrDefault(r => r.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));

            if (resourceName is null)
            {
                continue;
            }

            var content = await ReadResourceAsync(assembly, resourceName);
            var newHash = ComputeSha256(content);

            if (activeAgreements.TryGetValue(type, out var currentActive))
            {
                var currentHash = ComputeSha256(currentActive.Content);

                if (currentHash == newHash)
                {
                    continue;
                }

                currentActive.IsActive = false;
            }

            db.Agreements.Add(new Agreement
            {
                Type = type,
                Content = content,
                IsActive = true,
                PublishedAt = DateTime.UtcNow,
            });
        }

        await db.SaveChangesAsync();
    }

    private static async Task<string> ReadResourceAsync(Assembly assembly, string resourceName)
    {
        await using var stream = assembly.GetManifestResourceStream(resourceName)!;
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return await reader.ReadToEndAsync();
    }

    private static string ComputeSha256(string text)
    {
        var normalized = text.Replace("\r\n", "\n").Trim();
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
        return Convert.ToHexString(bytes);
    }
}
