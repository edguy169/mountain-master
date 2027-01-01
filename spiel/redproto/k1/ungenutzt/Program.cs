// Welche Aufrufe im Kern erreicht keine Seite? Start: alle Glieder unter Seiten/, Bruecke.cs und die Baumeister des Spielkerns.
// Aufruf: dotnet run -c Release -- <Ordner spiel>
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var wurzel = args[0];
var opt = new CSharpParseOptions(LanguageVersion.Preview);
List<SyntaxTree> Lies(string o) => Directory.EnumerateFiles(Path.Combine(wurzel, o), "*.cs", SearchOption.AllDirectories)
    .Where(f => !f.Contains("/obj/") && !f.Contains("/bin/")).Select(f => CSharpSyntaxTree.ParseText(File.ReadAllText(f), opt, f)).ToList();
var kern = Lies("kern"); var tests = Lies("kern.tests");
var glob = CSharpSyntaxTree.ParseText("global using System; global using System.IO; global using System.Linq; global using System.Collections.Generic; global using System.Net.Http; global using System.Threading; global using System.Threading.Tasks;", opt);
var refs = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(':').Where(p => !p.Contains("CodeAnalysis") && !p.EndsWith("ungenutzt.dll")).Select(p => (MetadataReference)MetadataReference.CreateFromFile(p)).ToList();
var ko = CSharpCompilation.Create("MountainMaster.Kern", kern.Append(glob), refs, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));
var fehler = ko.GetDiagnostics().Count(d => d.Severity == DiagnosticSeverity.Error); foreach (var d in ko.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error)) Console.Error.WriteLine(d.ToString());

// Glied = Methode, Eigenschaft, Feld, Baumeister. Kanten: was sein Text benennt
ISymbol? Glied(SemanticModel m, SyntaxNode n)
{
    for (var k = n; k is not null; k = k.Parent)
    {
        if (k is LocalFunctionStatementSyntax) continue;
        if (k is BaseMethodDeclarationSyntax or BasePropertyDeclarationSyntax) return m.GetDeclaredSymbol(k);
        if (k is VariableDeclaratorSyntax v && v.Parent?.Parent is BaseFieldDeclarationSyntax) return m.GetDeclaredSymbol(v);
        if (k is BaseTypeDeclarationSyntax t) return m.GetDeclaredSymbol(t);
    }
    return null;
}
ISymbol Kopf(ISymbol s) => s switch { IMethodSymbol { ReducedFrom: { } r } => r.OriginalDefinition, IMethodSymbol { AssociatedSymbol: { } a } => a.OriginalDefinition, _ => s.OriginalDefinition };
var kanten = new Dictionary<ISymbol, HashSet<ISymbol>>(SymbolEqualityComparer.Default);
void Kante(ISymbol von, ISymbol nach) { von = Kopf(von); if (!kanten.TryGetValue(von, out var h)) kanten[von] = h = new(SymbolEqualityComparer.Default); h.Add(Kopf(nach)); }
foreach (var baum in kern)
{
    var m = ko.GetSemanticModel(baum);
    foreach (var n in baum.GetRoot().DescendantNodes())
    {
        if (n is not (SimpleNameSyntax or BaseObjectCreationExpressionSyntax or ConstructorInitializerSyntax or ElementAccessExpressionSyntax or BaseTypeSyntax)) continue;
        var von = Glied(m, n); if (von is null) continue;
        if (n is BaseTypeSyntax) continue;
        var info = m.GetSymbolInfo(n); var ziele = info.Symbol is { } s ? new[] { s } : info.CandidateSymbols.ToArray();
        foreach (var z in ziele) if (z is IMethodSymbol or IPropertySymbol or IFieldSymbol or INamedTypeSymbol && (z.OriginalDefinition.DeclaringSyntaxReferences.Length > 0 || Kopf(z).DeclaringSyntaxReferences.Length > 0)) Kante(von, z);
    }
}
// Alle Typen und Glieder
IEnumerable<INamedTypeSymbol> Typen(INamespaceOrTypeSymbol n) => n.GetMembers().SelectMany(x => x switch { INamespaceSymbol ns => Typen(ns), INamedTypeSymbol t => new[] { t }.Concat(Typen(t)), _ => Enumerable.Empty<INamedTypeSymbol>() });
var typen = Typen(ko.Assembly.GlobalNamespace).ToList();
bool InSeiten(ISymbol s) => s.DeclaringSyntaxReferences.Any(r => r.SyntaxTree.FilePath.Contains("/kern/Seiten/") || r.SyntaxTree.FilePath.EndsWith("/Bruecke.cs"));
var erreicht = new HashSet<ISymbol>(SymbolEqualityComparer.Default); var offen = new Stack<ISymbol>();
void Nimm(ISymbol s) { s = Kopf(s); if (erreicht.Add(s)) offen.Push(s); }
foreach (var t in typen) { foreach (var x in t.GetMembers()) if (InSeiten(x)) Nimm(x); if (t.Name == "Spielkern") foreach (var c in t.Constructors) Nimm(c); }
void Laufe()
{
    while (true)
    {
        while (offen.Count > 0)
        {
            var s = offen.Pop();
            if (s is INamedTypeSymbol t) { foreach (var x in t.GetMembers()) if (x is IFieldSymbol or IMethodSymbol { MethodKind: MethodKind.StaticConstructor or MethodKind.Constructor }) Nimm(x); }
            else { if (s.ContainingType is { } ct) Nimm(ct); }
            if (kanten.TryGetValue(s, out var h)) foreach (var z in h) Nimm(z);
        }
        // Überschreibungen und Schnittstellen erreichter Glieder in erreichten Typen
        bool neu = false;
        foreach (var t in typen.Where(t => erreicht.Contains(t)))
        {
            foreach (var x in t.GetMembers())
            {
                if (erreicht.Contains(Kopf(x))) continue;
                var basis = x switch { IMethodSymbol m => (ISymbol?)m.OverriddenMethod, IPropertySymbol p => p.OverriddenProperty, _ => null };
                if (basis is not null && (erreicht.Contains(Kopf(basis)) || basis.DeclaringSyntaxReferences.Length == 0)) { Nimm(x); neu = true; }
            }
            foreach (var i in t.AllInterfaces) foreach (var im in i.GetMembers()) if (t.FindImplementationForInterfaceMember(im) is { } impl && (erreicht.Contains(Kopf(im)) || i.DeclaringSyntaxReferences.Length == 0) && !erreicht.Contains(Kopf(impl))) { Nimm(impl); neu = true; }
        }
        if (!neu) break;
    }
}
Laufe();
// Mit "felder": Angaben, die geladen oder gesetzt, aber von keinem erreichten Aufruf je gelesen werden (außer im Baumeister)
if (args.Length > 1 && args[1] == "felder")
{
    var gelesen = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
    foreach (var baum in kern)
    {
        var m = ko.GetSemanticModel(baum);
        foreach (var n in baum.GetRoot().DescendantNodes().OfType<SimpleNameSyntax>())
        {
            var z = m.GetSymbolInfo(n).Symbol; if (z is not (IFieldSymbol or IPropertySymbol)) continue;
            SyntaxNode a = n; if (a.Parent is MemberAccessExpressionSyntax ma && ma.Name == a) a = ma;
            if (a.Parent is AssignmentExpressionSyntax zu && zu.Left == a && zu.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.SimpleAssignmentExpression)) continue;
            var von = Glied(m, n); if (von is null || !erreicht.Contains(Kopf(von))) continue;
            if (von is IMethodSymbol { MethodKind: MethodKind.Constructor or MethodKind.StaticConstructor }) continue;
            gelesen.Add(z.OriginalDefinition);
        }
    }
    foreach (var t in typen.Where(t => erreicht.Contains(t) && !t.IsRecord).OrderBy(t => t.Locations[0].SourceTree?.FilePath))
        foreach (var x in t.GetMembers())
        {
            if (x is not IFieldSymbol f || f.IsImplicitlyDeclared || f.IsConst || gelesen.Contains(f)) continue;
            var l = x.Locations[0].GetLineSpan(); var p = Path.GetRelativePath(Path.Combine(wurzel, "kern"), l.Path); if (p.StartsWith("Karriere")) continue;
            Console.WriteLine($"DATEN\t{t.Name}.{x.Name}\t{p}:{l.StartLinePosition.Line + 1}");
        }
    return;
}
var zurueck = new Dictionary<ISymbol, List<string>>(SymbolEqualityComparer.Default);
foreach (var (von, h) in kanten) foreach (var z in h) { if (!zurueck.TryGetValue(z, out var l)) zurueck[z] = l = new(); if (!SymbolEqualityComparer.Default.Equals(von, z)) l.Add(von.ContainingType?.Name + "." + von.Name); }
// Namen, die die Prüfungen benutzen
var testNamen = tests.SelectMany(b => b.GetRoot().DescendantNodes().OfType<SimpleNameSyntax>().Select(x => x.Identifier.Text)).ToHashSet();
string Ort(ISymbol s) { var l = s.Locations[0].GetLineSpan(); return Path.GetRelativePath(Path.Combine(wurzel, "kern"), l.Path) + ":" + (l.StartLinePosition.Line + 1); }
int n1 = 0, n2 = 0;
foreach (var t in typen.OrderBy(t => t.Locations[0].SourceTree?.FilePath))
    foreach (var x in t.GetMembers())
    {
        if (x.IsImplicitlyDeclared || x is INamedTypeSymbol || x is IFieldSymbol) continue;
        if (x is IMethodSymbol m && m.MethodKind is not (MethodKind.Ordinary)) continue;
        if (x.DeclaredAccessibility is Accessibility.Private or Accessibility.Protected) continue;
        if (erreicht.Contains(Kopf(x)) || x.Name is "ToString" or "Equals" or "GetHashCode" or "Deconstruct" or "PrintMembers" or "EqualityContract") continue;
        bool test = testNamen.Contains(x.Name); if (test) n1++; else n2++;
        Console.WriteLine($"{(test ? "PRUEF" : "TOT")}\t{t.Name}.{x.Name}\t{Ort(x)}\t{x.Kind}\t{(zurueck.TryGetValue(Kopf(x), out var r) ? string.Join(",", r.Distinct()) : "")}");
    }
Console.Error.WriteLine($"Fehler beim Lesen: {fehler}, erreicht {erreicht.Count}, nur Pruefungen {n1}, niemand {n2}");
