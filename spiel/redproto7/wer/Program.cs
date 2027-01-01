using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Text.RegularExpressions;
using Red5F;

// Liste 4: jede Stelle, die Leute, Teams, Lager oder Sachen durchgeht (foreach, Linq, Anzahl, fester Platz).
// Aufruf: wer <kern> <liste.tsv> [umbauen]. Mit "umbauen" (nur in einer KOPIE) wird an jede Stelle eine Zählung gesetzt.
var c = Quelle.Lade(args[0]); bool umbauen = args.Length > 2;
var sorten = new HashSet<string> { "Mitglied", "Expeditionsteilnehmer", "Berggruppe", "Abenteuergruppe", "Team", "Lager", "Geher", "Person", "Marschierer", "Kletterer", "Koerper", "Expeditionslager", "Firmenteam", "Helfer", "Nothelfer", "ToterAmBerg", "Kontakt", "Eingeteilt", "Kletterplan", "Leuteblick", "Lagerblick", "TeamStand", "Seilschaft", "Mensch", "Expeditionsmitglied", "Tourteilnehmer", "INotfallhelfer", "Leidender", "Anwaerter", "Rollenanwaerter", "AndererAmBerg", "TeamInDerNaehe", "Rettungseinsatz", "Belegung", "KleineLawine" };
var gefiltert = new Regex(@"\b(Lebt|Tot|Da|Lebende|Aktiv|Weg|Heim|Vermisst|Steht|TourLaeuft|Brauchbar\w*|TotBekannt|FastTot|Geht)\b");
var alleSorten = new Dictionary<string, int>();
var liste = new List<string> { "nr\tstelle\tin\tsorte\tquelle\twie\tfilter\tmessung\ttext" };
int nr = 0;
ITypeSymbol Element(ITypeSymbol t)
{
    if (t is null || t.SpecialType == SpecialType.System_String) return null;
    if (t is IArrayTypeSymbol a) return a.ElementType;
    if (t is INamedTypeSymbol n && n.Name == "IEnumerable" && n.TypeArguments.Length == 1) return n.TypeArguments[0];
    return t.AllInterfaces.FirstOrDefault(i => i.Name == "IEnumerable" && i.TypeArguments.Length == 1)?.TypeArguments[0];
}
foreach (var baum in c.SyntaxTrees.Where(Quelle.Zaehlt))
{
    var m = c.GetSemanticModel(baum); var ids = new Dictionary<SyntaxNode, (int, bool)>();
    foreach (var s in baum.GetRoot().DescendantNodes().OfType<ExpressionSyntax>())
    {
        string wie = null; SyntaxNode ganz = s; var p = s.Parent;
        if (p is ForEachStatementSyntax f && f.Expression == s) { wie = "foreach"; ganz = f; }
        else if (p is MemberAccessExpressionSyntax ma && ma.Expression == s)
        {
            var name = ma.Name.Identifier.Text;
            if (ma.Parent is InvocationExpressionSyntax inv && m.GetSymbolInfo(inv).Symbol is IMethodSymbol ms && ms.ContainingType?.Name == "Enumerable") wie = name;
            else if (name is "Count" or "Length") wie = "Anzahl";
            else if (name is "Find" or "FindIndex" or "FindAll" or "Exists" or "ForEach" or "TrueForAll" or "RemoveAll") wie = name;
        }
        else if (p is ElementAccessExpressionSyntax ea && ea.Expression == s) wie = "Platz[..]";
        else if (p is ArgumentSyntax { Parent: ArgumentListSyntax { Parent: InvocationExpressionSyntax inv2 } } && m.GetSymbolInfo(inv2).Symbol is IMethodSymbol ms2 && ms2.ContainingType?.Name == "Enumerable") wie = "Argument " + ms2.Name;
        if (wie is null) continue;
        // eine Linq-Kette zählt nur einmal, an ihrer Wurzel
        if (s is InvocationExpressionSyntax si && m.GetSymbolInfo(si).Symbol is IMethodSymbol ks && ks.ContainingType?.Name == "Enumerable") continue;
        var typ = m.GetTypeInfo(s).Type; var el = Element(typ); if (el is null) continue;
        var quelle = Quelle.Einzeilig(s.ToString(), 60);
        var letzter = Regex.Match(quelle, @"(\w+)(\(.*\)|\[.*\])?[!?]?$").Groups[1].Value;
        bool zahlen = el.SpecialType == SpecialType.System_Int32 && Regex.IsMatch(letzter, "Leute|Helfer|Tote|Gruppe|Team|_stumm|Nummern|Wer|Lager", RegexOptions.IgnoreCase);
        bool zelte = el.Name == "Geraetezustand";
        var eigen = el.ContainingNamespace?.ToString().StartsWith("MountainMaster") == true && el.TypeKind != TypeKind.Enum; if (eigen) alleSorten[el.Name] = alleSorten.GetValueOrDefault(el.Name) + 1;
        if (!sorten.Contains(el.Name) && !zahlen && !zelte) continue;
        while (ganz is ExpressionSyntax && ganz.Parent is MemberAccessExpressionSyntax or InvocationExpressionSyntax or ElementAccessExpressionSyntax or ConditionalAccessExpressionSyntax) ganz = ganz.Parent;
        var text = ganz.ToString();
        var filter = gefiltert.IsMatch(letzter) ? "Quelle schon gefiltert" : gefiltert.IsMatch(text) ? "an der Stelle gefiltert" : "ohne Filter";
        bool nameof = s.Ancestors().OfType<InvocationExpressionSyntax>().Any(a => a.Expression is IdentifierNameSyntax { Identifier.Text: "nameof" });
        bool bedingt = s.DescendantNodesAndSelf().Any(x => x is MemberBindingExpressionSyntax or ElementBindingExpressionSyntax) || s.Ancestors().Any(a => a is ExpressionColonSyntax);
        bool traege = typ is INamedTypeSymbol { Name: "IEnumerable" };
        bool fest = typ is IArrayTypeSymbol || typ.AllInterfaces.Any(i => i.Name is "IReadOnlyCollection" or "ICollection") || typ.Name is "IReadOnlyCollection" or "IReadOnlyList" or "ICollection" or "IList";
        bool messbar = !nameof && !bedingt && (traege || fest) && !typ.IsRefLikeType;
        int id = nr++;
        if (messbar) ids[s] = (id, traege);
        liste.Add(string.Join("\t", id, Quelle.Zeile(s), Quelle.In(s), el.Name, quelle, wie, filter, messbar ? "gemessen" : "ohne", Quelle.Einzeilig(text, 200)));
    }
    if (umbauen && ids.Count > 0) File.WriteAllText(baum.FilePath, new Umbau(ids).Visit(baum.GetRoot()).ToFullString());
}
File.WriteAllLines(args[1], liste);
Console.WriteLine($"{nr} Stellen");
Console.WriteLine(string.Join(", ", alleSorten.OrderByDescending(x => x.Value).Select(x => (sorten.Contains(x.Key) ? "+" : "-") + x.Key + " " + x.Value)));

class Umbau(Dictionary<SyntaxNode, (int Id, bool Traege)> ids) : CSharpSyntaxRewriter
{
    public override SyntaxNode Visit(SyntaxNode node)
    {
        var neu = base.Visit(node);
        if (node is null || !ids.TryGetValue(node, out var i)) return neu;
        var um = SyntaxFactory.ParseExpression($"MountainMaster.Kern.WerDa.{(i.Traege ? "E" : "M")}({i.Id}, {((ExpressionSyntax)neu).WithoutTrivia().ToFullString()})");
        return um.WithTriviaFrom(neu);
    }
}
