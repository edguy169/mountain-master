using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Red5F;

/// <summary>Übersetzt den Kern mit Roslyn, damit man ihn Stelle für Stelle befragen kann.</summary>
public static class Quelle
{
    public static string Kernordner;
    public static CSharpCompilation Lade(string kern)
    {
        Kernordner = Path.GetFullPath(kern);
        var opt = new CSharpParseOptions(LanguageVersion.Preview);
        var dateien = Directory.GetFiles(Kernordner, "*.cs", SearchOption.AllDirectories).Where(f => !f.Contains("/bin/") && !f.Contains("/obj/")).OrderBy(f => f, StringComparer.Ordinal).ToList();
        dateien.AddRange(Directory.GetFiles(Path.Combine(Kernordner, "obj", "Release", "net10.0"), "*.GlobalUsings.g.cs"));
        var baeume = dateien.Select(f => CSharpSyntaxTree.ParseText(File.ReadAllText(f), opt, f)).ToList();
        var refs = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")).Split(Path.PathSeparator).Where(p => !Path.GetFileName(p).StartsWith("Microsoft.CodeAnalysis") && !p.EndsWith("Stellen.dll") && !p.EndsWith("Grenzen.dll")).Select(p => (MetadataReference)MetadataReference.CreateFromFile(p)).ToList();
        var c = CSharpCompilation.Create("Kern", baeume, refs, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
        var fehler = c.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error && d.Id != "CS8795").ToList();
        if (fehler.Count > 0) throw new Exception("Übersetzen: " + string.Join("\n", fehler.Take(10)));
        return c;
    }
    public static string Kurz(string pfad) => pfad.StartsWith(Kernordner) ? pfad[(Kernordner.Length + 1)..] : pfad;
    /// <summary>Im Auftrag: alles außer World Mode, dazu die Kindheit und was vom World Mode am Berg hängt.</summary>
    public static bool Zaehlt(SyntaxTree t)
    {
        var p = Kurz(t.FilePath); if (p.StartsWith("obj")) return false;
        if (p.StartsWith("Karriere/") || p.Contains("Karriere")) return p.Contains("/Kindheit") || p.Contains("Kindheit") || AmBerg.Any(x => p.EndsWith("/" + x));
        return true;
    }
    public static readonly string[] AmBerg = { "Bergzustand.cs", "Beben.cs", "Lawine.cs", "BergtourFern.cs", "Jugend.cs", "Kindertouren.cs" };
    public static string Zeile(SyntaxNode n) => $"{Kurz(n.SyntaxTree.FilePath)}:{n.SyntaxTree.GetLineSpan(n.Span).StartLinePosition.Line + 1}";
    public static string In(SyntaxNode n)
    {
        var m = n.Ancestors().FirstOrDefault(a => a is BaseMethodDeclarationSyntax or PropertyDeclarationSyntax or LocalFunctionStatementSyntax or IndexerDeclarationSyntax);
        var t = n.Ancestors().OfType<TypeDeclarationSyntax>().FirstOrDefault()?.Identifier.Text ?? "";
        return t + "." + m switch { MethodDeclarationSyntax x => x.Identifier.Text, PropertyDeclarationSyntax x => x.Identifier.Text, LocalFunctionStatementSyntax x => x.Identifier.Text, ConstructorDeclarationSyntax => "ctor", _ => "?" };
    }
    public static string Einzeilig(string s, int max = 160) { s = System.Text.RegularExpressions.Regex.Replace(s, @"\s+", " ").Trim(); return s.Length <= max ? s : s[..max] + "…"; }
}
