using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using Valley.Domain;

public sealed class CatalogGuard : IPreprocessBuildWithReport
{
    public int callbackOrder=>0;
    public void OnPreprocessBuild(BuildReport report)
    {
        var source=File.ReadAllText("../content/balance.json").Replace("\r\n","\n");
        using var hash=SHA256.Create();
        var digest=System.BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(source)))
            .Replace("-","").ToLowerInvariant();
        if(digest!=Catalog.SourceHash)
            throw new BuildFailedException("Catalogue périmé. Exécuter python tools/catalog.py et réimporter.");
    }
}
