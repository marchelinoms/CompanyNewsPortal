using System.Text.Json;
using Microsoft.Extensions.FileProviders;

namespace CompanyNewsPortal.Web.Services;

public sealed class ViteManifestService : IViteManifestService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ViteManifestService> _logger;

    private readonly object _lock = new();
    private DateTime _lastWriteUtc;
    private Dictionary<string, ViteManifestEntry>? _cachedManifest;

    public ViteManifestService(IWebHostEnvironment environment, ILogger<ViteManifestService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public ViteEntryAssets? TryGetEntryAssets(string entryKey)
    {
        try
        {
            Dictionary<string, ViteManifestEntry>? manifest = GetManifest();
            if (manifest is null)
            {
                return null;
            }

            if (!manifest.TryGetValue(entryKey, out ViteManifestEntry? entry) || string.IsNullOrWhiteSpace(entry.File))
            {
                return null;
            }

            string scriptPath = "/react/" + entry.File.TrimStart('/');
            var cssPaths = (entry.Css ?? Array.Empty<string>())
                .Select(p => "/react/" + p.TrimStart('/'))
                .ToList();

            return new ViteEntryAssets(scriptPath, cssPaths);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to read Vite manifest");
            return null;
        }
    }

    private Dictionary<string, ViteManifestEntry>? GetManifest()
    {
        string manifestPath = Path.Combine(_environment.WebRootPath, "react", ".vite", "manifest.json");
        var fileInfo = _environment.WebRootFileProvider.GetFileInfo("react/.vite/manifest.json");

        if (!fileInfo.Exists)
        {
            return null;
        }

        DateTime lastWriteUtc = fileInfo.LastModified.UtcDateTime;

        lock (_lock)
        {
            if (_cachedManifest is not null && lastWriteUtc <= _lastWriteUtc)
            {
                return _cachedManifest;
            }

            using Stream stream = File.OpenRead(manifestPath);
            var manifest = JsonSerializer.Deserialize<Dictionary<string, ViteManifestEntry>>(stream, JsonOptions);

            _cachedManifest = manifest;
            _lastWriteUtc = lastWriteUtc;
            return _cachedManifest;
        }
    }

    private sealed class ViteManifestEntry
    {
        public string? File { get; init; }
        public string[]? Css { get; init; }
    }
}
