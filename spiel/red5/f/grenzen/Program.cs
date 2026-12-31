using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Red5F;

// Baut in eine KOPIE des Kerns an jeden Größenvergleich eine Zählung: wie oft kleiner, genau gleich, größer.
// Die Werte werden nur mitgeschrieben und unverändert weitergegeben. Aufruf: grenzen <kern der Kopie> [ohne.txt]
var c = Quelle.Lade(args[0]);
var ohne = args.Length > 1 && File.Exists(args[1]) ? File.ReadAllLines(args[1]).Select(int.Parse).ToHashSet() : new HashSet<int>();
int nr = 0, drin = 0; var liste = new List<string>();
foreach (var baum in c.SyntaxTrees.Where(Quelle.Zaehlt))
{
    var ids = new Dictionary<SyntaxNode, int>();
    foreach (var n in baum.GetRoot().DescendantNodes())
    {
        bool bin = n is BinaryExpressionSyntax b && b.Kind() is SyntaxKind.LessThanExpression or SyntaxKind.LessThanOrEqualExpression or SyntaxKind.GreaterThanExpression or SyntaxKind.GreaterThanOrEqualExpression;
        if (!bin && n is not RelationalPatternSyntax) continue;
        int id = nr++;
        bool fest = n.Ancestors().Any(a => a is AttributeSyntax or ParameterSyntax or EnumMemberDeclarationSyntax || a is FieldDeclarationSyntax f && f.Modifiers.Any(SyntaxKind.ConstKeyword) || a is LocalDeclarationStatementSyntax l && l.IsConst);
        if (bin && !fest && !ohne.Contains(id)) { ids[n] = id; drin++; }
        liste.Add($"{id}\t{Quelle.Zeile(n)}\t{(ids.ContainsKey(n) ? "gemessen" : "ohne")}");
    }
    if (ids.Count > 0) File.WriteAllText(baum.FilePath, new Umbau(ids).Visit(baum.GetRoot()).ToFullString());
}
File.WriteAllLines(Path.Combine(Quelle.Kernordner, "..", "grenzen_ids.tsv"), liste);
Console.WriteLine($"{drin} von {nr} Vergleichen mit Messpunkt");

class Umbau(Dictionary<SyntaxNode, int> ids) : CSharpSyntaxRewriter
{
    public override SyntaxNode VisitBinaryExpression(BinaryExpressionSyntax node)
    {
        var neu = (BinaryExpressionSyntax)base.VisitBinaryExpression(node);
        if (!ids.TryGetValue(node, out int id)) return neu;
        ExpressionSyntax Um(string seite, ExpressionSyntax e) => SyntaxFactory.ParseExpression($"global::MountainMaster.Kern.Vgl.{seite}({id}, {e.WithoutTrivia().ToFullString()})").WithTriviaFrom(e);
        return neu.WithLeft(Um("L", neu.Left)).WithRight(Um("R", neu.Right));
    }
}
