using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// Baut in eine KOPIE des Kerns Messpunkte ein: vor und nach jeder Methode, die Vorräte oder Leute anfasst, und vor jeder einzelnen Stelle. Am Ablauf ändert sich nichts.
// Aufruf: zaehler <kern der Kopie> <stellen.tsv>
string kern = Path.GetFullPath(args[0]);
var stellen = File.ReadAllLines(args[1]).Select((z, i) => { var p = z.Split('\t'); var o = p[2].Split(' ')[0].Split(':'); return (Nr: i, Sorte: p[0], Feld: p[1].Split('.')[^1], Datei: o[0], Zeile: int.Parse(o[1]), Wer: p[2]); }).ToList();
var drin = new HashSet<int>();
foreach (var datei in stellen.Where(s => !s.Wer.Contains("[ctor]") && (!s.Datei.StartsWith("Karriere/") || s.Datei.Contains("Kindheit"))).GroupBy(s => s.Datei))
{
    string pfad = Path.Combine(kern, datei.Key), text = File.ReadAllText(pfad);
    var baum = CSharpSyntaxTree.ParseText(text, new CSharpParseOptions(LanguageVersion.Preview)); var wurzel = baum.GetRoot();
    var ein = new List<(int Von, int Laenge, string Neu, int Rang)>(); var methoden = new HashSet<SyntaxNode>(); var saetze = new Dictionary<StatementSyntax, SortedSet<int>>();
    foreach (var s in datei)
    {
        var zeile = baum.GetText().Lines[s.Zeile - 1].Span;
        var orte = wurzel.DescendantNodes(zeile).OfType<SimpleNameSyntax>().Where(n => zeile.Contains(n.SpanStart) && n.Identifier.Text == s.Feld).ToList();
        foreach (var n in orte)
        {
            var st = n.Ancestors().OfType<StatementSyntax>().FirstOrDefault(x => x is not BlockSyntax);
            var m = n.Ancestors().FirstOrDefault(a => a is MethodDeclarationSyntax or LocalFunctionStatementSyntax or AccessorDeclarationSyntax);
            if (m is null) continue; methoden.Add(m); drin.Add(s.Nr);
            if (st is null) continue;
            if (!saetze.TryGetValue(st, out var nrn)) saetze[st] = nrn = new(); nrn.Add(s.Nr);
        }
    }
    foreach (var (st, nrn) in saetze)
    {
        string marke = string.Concat(nrn.Select(x => $"MountainMaster.Kern.Zaehl.Stelle({x});"));
        if (st.Parent is BlockSyntax or SwitchSectionSyntax) ein.Add((st.SpanStart, 0, marke, 2));
        else if (st is not LocalDeclarationStatementSyntax) { ein.Add((st.SpanStart, 0, "{ " + marke, 2)); ein.Add((st.Span.End, 0, " }", -2)); }
    }
    foreach (var m in methoden)
    {
        string name = $"{datei.Key}:{m.Ancestors().OfType<TypeDeclarationSyntax>().First().Identifier.Text}." + m switch { MethodDeclarationSyntax x => x.Identifier.Text, LocalFunctionStatementSyntax x => x.Identifier.Text, _ => "?" };
        var (block, pfeil, semikolon, leer) = m switch
        {
            MethodDeclarationSyntax x => (x.Body, x.ExpressionBody, x.SemicolonToken, x.ReturnType.ToString() == "void"),
            LocalFunctionStatementSyntax x => (x.Body, x.ExpressionBody, x.SemicolonToken, x.ReturnType.ToString() == "void"),
            AccessorDeclarationSyntax x => (x.Body, x.ExpressionBody, x.SemicolonToken, !x.IsKind(SyntaxKind.GetAccessorDeclaration)),
            _ => (null, null, default(SyntaxToken), true)
        };
        string rein = $"MountainMaster.Kern.Zaehl.Rein(\"{name}\"); try ", raus = $" finally {{ MountainMaster.Kern.Zaehl.Raus(\"{name}\"); }}";
        if (block is not null) { ein.Add((block.SpanStart, 0, "{ " + rein, 0)); ein.Add((block.Span.End, 0, raus + " }", 0)); }
        else if (pfeil is not null)
        {
            bool wirft = pfeil.Expression is ThrowExpressionSyntax;
            ein.Add((pfeil.ArrowToken.SpanStart, pfeil.ArrowToken.Span.Length, "{ " + rein + "{ " + (leer || wirft ? "" : "return "), 1));
            ein.Add((semikolon.SpanStart, semikolon.Span.Length, "; }" + raus + " }", -1));
        }
    }
    foreach (var e in ein.OrderByDescending(e => e.Von).ThenByDescending(e => e.Rang)) text = text[..e.Von] + e.Neu + text[(e.Von + e.Laenge)..];
    File.WriteAllText(pfad, text);
}
Console.WriteLine($"{drin.Count} Stellen mit Messpunkt von {stellen.Count}");
foreach (var s in stellen.Where(s => !drin.Contains(s.Nr))) Console.WriteLine($"ohne\t{s.Sorte}\t{s.Feld}\t{s.Wer}");
return 0;
