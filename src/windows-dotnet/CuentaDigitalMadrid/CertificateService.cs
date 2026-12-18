using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace CuentaDigitalMadrid;

public static class CertificateService
{
    public static IReadOnlyList<CertificateInfo> ListPersonalCertificates()
    {
        var results = new List<CertificateInfo>();
        try
        {
            using var store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            store.Open(OpenFlags.ReadOnly);
            foreach (var cert in store.Certificates)
            {
                if (!cert.HasPrivateKey) continue;
                var info = CertificateInfo.From(cert);
                if (info.IsRelevantForMadrid) results.Add(info);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[aviso] No se pudo leer el almacén de certificados: {ex.Message}");
        }

        // Deduplicate by thumbprint and sort by relevance then expiry
        return results
            .GroupBy(c => c.Thumbprint, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .OrderByDescending(c => c.IsLikelyDniE)
            .ThenByDescending(c => c.NotAfter)
            .ToList();
    }

    public static CertificateInfo? PickCertificateInteractive(IReadOnlyList<CertificateInfo> certs)
    {
        if (certs.Count == 0) return null;
        if (certs.Count == 1) return certs[0];

        Console.WriteLine();
        Console.WriteLine("Se han encontrado varios certificados. Selecciona uno:");
        for (int i = 0; i < certs.Count; i++)
        {
            var c = certs[i];
            var tag = c.IsLikelyDniE ? " [DNIe]" : c.IsLikelyFnmt ? " [FNMT]" : c.IsLikelyCamerfirma ? " [Camerfirma]" : "";
            Console.WriteLine($"  {i + 1}. {c.SubjectCommonName}{tag}");
            Console.WriteLine($"     Emisor: {c.IssuerCommonName}");
            Console.WriteLine($"     Válido hasta: {c.NotAfter:yyyy-MM-dd}  Huella: {c.Thumbprint[..Math.Min(16, c.Thumbprint.Length)]}...");
        }
        Console.Write("Opción (número, Enter para el primero): ");
        var input = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(input)) return certs[0];
        if (int.TryParse(input, out int n) && n >= 1 && n <= certs.Count) return certs[n - 1];
        Console.WriteLine("Selección no válida, se usa el primero.");
        return certs[0];
    }
}

public sealed record CertificateInfo(
    string SubjectCommonName,
    string IssuerCommonName,
    string Thumbprint,
    DateTime NotAfter,
    DateTime NotBefore,
    bool IsLikelyFnmt,
    bool IsLikelyCamerfirma,
    bool IsLikelyDniE)
{
    public bool IsRelevantForMadrid => IsLikelyFnmt || IsLikelyCamerfirma || IsLikelyDniE || LooksLikePersonalCert();

    private bool LooksLikePersonalCert()
    {
        // Accept personal certificates from other qualified providers too
        return !string.IsNullOrWhiteSpace(SubjectCommonName)
               && NotAfter > DateTime.Now.AddDays(-1);
    }

    public static CertificateInfo From(X509Certificate2 cert)
    {
        var subject = cert.Subject ?? string.Empty;
        var issuer = cert.Issuer ?? string.Empty;
        var subjectCn = ExtractCn(subject);
        var issuerCn = ExtractCn(issuer);

        bool isFnmt = ContainsAny(issuer, "FNMT", "FABRICA NACIONAL DE MONEDA", "AC FNMT", "FNMT-RCM");
        bool isCamerfirma = ContainsAny(issuer, "CAMERFIRMA", "AC CAMERFIRMA");
        bool isDnie = ContainsAny(issuer, "DIRECCION GENERAL DE LA POLICIA", "DNIE", "AC DNIE")
                      || ContainsAny(subject, "ELECTRONIC IDENTITY", "DNI ");

        return new CertificateInfo(
            SubjectCommonName: string.IsNullOrWhiteSpace(subjectCn) ? subject : subjectCn,
            IssuerCommonName: string.IsNullOrWhiteSpace(issuerCn) ? issuer : issuerCn,
            Thumbprint: cert.Thumbprint ?? string.Empty,
            NotAfter: cert.NotAfter,
            NotBefore: cert.NotBefore,
            IsLikelyFnmt: isFnmt,
            IsLikelyCamerfirma: isCamerfirma,
            IsLikelyDniE: isDnie);
    }

    private static string ExtractCn(string dn)
    {
        // Simple CN extraction that handles common DN formats
        foreach (var part in dn.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (part.StartsWith("CN=", StringComparison.OrdinalIgnoreCase))
                return part.Substring(3).Trim();
            if (part.StartsWith("CN =", StringComparison.OrdinalIgnoreCase))
                return part.Substring(4).Trim();
        }
        // Some certs use SERIALNUMBER + GIVENNAME + SURNAME without CN
        var nameParts = new List<string>();
        foreach (var part in dn.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (part.StartsWith("GIVENNAME=", StringComparison.OrdinalIgnoreCase)) nameParts.Insert(0, part.Substring(10).Trim());
            else if (part.StartsWith("SURNAME=", StringComparison.OrdinalIgnoreCase)) nameParts.Add(part.Substring(8).Trim());
        }
        if (nameParts.Count > 0) return string.Join(" ", nameParts);
        return dn;
    }

    private static bool ContainsAny(string haystack, params string[] needles)
    {
        foreach (var n in needles)
        {
            if (haystack.Contains(n, StringComparison.OrdinalIgnoreCase)) return true;
        }
        return false;
    }
}
