namespace CompanyNewsPortal.Web.Services;

public interface IViteManifestService
{
    ViteEntryAssets? TryGetEntryAssets(string entryKey);
}

public sealed record ViteEntryAssets(string ScriptPath, IReadOnlyList<string> CssPaths);
