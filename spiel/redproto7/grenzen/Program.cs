using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Red5F;

// Baut in eine KOPIE des Kerns an jeden Größenvergleich eine Zählung: wie oft darunter, genau darauf, darüber.
// Werte werden nur mitgeschrieben und unverändert weitergegeben. Aufruf: grenzen <kern der Kopie> <ids.tsv> [ohne.txt]
var c = Quelle.Lade(args[0]);
var ohne = args.Length > 2 && File.Exists(args[2]) ? File.ReadAllLines(args[2]).Where(x => x.Length > 0).Select(int.Parse).ToHashSet() : new HashSet<int>();
int nr = 0, drin = 0, muster = 0; var liste = new List<string>();
foreach (var baum in c.SyntaxTrees.Where(Quelle.Zaehlt))
{
    var sem = c.GetSemanticModel(baum);
    var ids = new Dictionary<SyntaxNode, int>(); var fix = new Dictionary<SyntaxNode, (bool Links, double Wert)>(); var aussen = new Dictionary<SyntaxNode, List<(int, double)>>();
    foreach (var n in baum.GetRoot().DescendantNodes())
    {
        bool bin = n is BinaryExpressionSyntax b && b.Kind() is SyntaxKind.LessThanExpression or SyntaxKind.LessThanOrEqualExpression or SyntaxKind.GreaterThanExpression or SyntaxKind.GreaterThanOrEqualExpression;
        if (!bin && n is not RelationalPatternSyntax) continue;
        int id = nr++; string stand = "ohne";
        bool fest = n.Ancestors().Any(a => a is AttributeSyntax or ParameterSyntax or EnumMemberDeclarationSyntax || a is FieldDeclarationSyntax f && f.Modifiers.Any(SyntaxKind.ConstKeyword) || a is LocalDeclarationStatementSyntax l && l.IsConst);
        if (!fest && !ohne.Contains(id))
        {
            if (bin)
            {
                var bb = (BinaryExpressionSyntax)n; double? Fest(ExpressionSyntax e) { var k = sem.GetConstantValue(e); return k.HasValue && k.Value is IConvertible cv && k.Value is not (char or string or bool) ? cv.ToDouble(System.Globalization.CultureInfo.InvariantCulture) : null; }
                ids[n] = id; stand = "gemessen"; drin++;
                if (Fest(bb.Right) is { } re) fix[n] = (false, re); else if (Fest(bb.Left) is { } li) fix[n] = (true, li);
            }
            else
            {
                var r = (RelationalPatternSyntax)n; SyntaxNode oben = r; while (oben.Parent is PatternSyntax) oben = oben.Parent;
                ExpressionSyntax wert = oben.Parent switch { IsPatternExpressionSyntax ip => ip.Expression, SwitchExpressionArmSyntax arm => ((SwitchExpressionSyntax)arm.Parent).GoverningExpression, CasePatternSwitchLabelSyntax cl => cl.Ancestors().OfType<SwitchStatementSyntax>().First().Expression, _ => null };
                var k = sem.GetConstantValue(r.Expression);
                if (wert is not null and not TupleExpressionSyntax && k.HasValue && k.Value is IConvertible cv && k.Value is not char)
                {
                    if (!aussen.TryGetValue(wert, out var l)) aussen[wert] = l = new();
                    l.Add((id, cv.ToDouble(System.Globalization.CultureInfo.InvariantCulture))); stand = "muster"; muster++;
                }
            }
        }
        liste.Add($"{id}\t{Quelle.Zeile(n)}\t{stand}");
    }
    if (ids.Count + aussen.Count > 0) File.WriteAllText(baum.FilePath, new Umbau(ids, aussen, fix).Visit(baum.GetRoot()).ToFullString());
}
File.WriteAllLines(args[1], liste);
Console.WriteLine($"{drin} Vergleiche und {muster} Muster von {nr} mit Messpunkt");

class Umbau(Dictionary<SyntaxNode, int> ids, Dictionary<SyntaxNode, List<(int, double)>> aussen, Dictionary<SyntaxNode, (bool Links, double Wert)> fix) : CSharpSyntaxRewriter
{
    public override SyntaxNode Visit(SyntaxNode node)
    {
        var neu = base.Visit(node);
        if (node is ExpressionSyntax && aussen.TryGetValue(node, out var l))
        {
            var e = (ExpressionSyntax)neu;
            string paare = string.Join(", ", l.Select(x => $"{x.Item1}d, {x.Item2.ToString("R", System.Globalization.CultureInfo.InvariantCulture)}d"));
            return SyntaxFactory.ParseExpression($"global::MountainMaster.Kern.Vgl.P({e.WithoutTrivia().ToFullString()}, new double[] {{ {paare} }})").WithTriviaFrom(e);
        }
        return neu;
    }
    public override SyntaxNode VisitBinaryExpression(BinaryExpressionSyntax node)
    {
        var neu = (BinaryExpressionSyntax)base.VisitBinaryExpression(node);
        if (!ids.TryGetValue(node, out int id)) return neu;
        if (fix.TryGetValue(node, out var f))
        {
            ExpressionSyntax U(ExpressionSyntax e) => SyntaxFactory.ParseExpression($"global::MountainMaster.Kern.Vgl.{(f.Links ? "Q" : "F")}({id}, {e.WithoutTrivia().ToFullString()}, {f.Wert.ToString("R", System.Globalization.CultureInfo.InvariantCulture)}d)").WithTriviaFrom(e);
            return f.Links ? neu.WithRight(U(neu.Right)) : neu.WithLeft(U(neu.Left));
        }
        ExpressionSyntax Um(string seite, ExpressionSyntax e) => SyntaxFactory.ParseExpression($"global::MountainMaster.Kern.Vgl.{seite}({id}, {e.WithoutTrivia().ToFullString()})").WithTriviaFrom(e);
        return neu.WithLeft(Um("L", neu.Left)).WithRight(Um("R", neu.Right));
    }
}
