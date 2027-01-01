// Schreibt in einer KOPIE des Kerns an jede Stelle mit Ersatzwert oder Fang einen Zaehler. Am Spiel selbst aendert sich nichts.
// Aufruf: Zaehler <Ordner der Kopie von spiel/kern> <Liste.tsv> [Datei mit ausgelassenen Nummern]
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var ordner = args[0];
var aus = args.Length > 2 && File.Exists(args[2]) ? File.ReadAllLines(args[2]).Where(x => x.Length > 0).Select(int.Parse).ToHashSet() : new HashSet<int>();
var r = new Umschreiber(aus);
foreach (var f in Directory.GetFiles(ordner, "*.cs", SearchOption.AllDirectories).OrderBy(x => x, StringComparer.Ordinal))
{
    var rel = Path.GetRelativePath(ordner, f);
    if (rel.StartsWith("obj") || rel.StartsWith("bin") || !rel.StartsWith("Karriere")) continue;
    var baum = CSharpSyntaxTree.ParseText(File.ReadAllText(f), new CSharpParseOptions(LanguageVersion.Preview), f);
    r.Datei = rel;
    var neu = r.Visit(baum.GetRoot());
    File.WriteAllText(f, neu.ToFullString());
}
File.WriteAllLines(args[1], r.Liste);
File.WriteAllText(Path.Combine(ordner, "ZaehlerHilfe.cs"), """
#nullable disable
using System.Collections.Concurrent;
public static class __M
{
    public static readonly long[] N = new long[60000], D = new long[60000];
    static __M()
    {
        AppDomain.CurrentDomain.ProcessExit += (_, _) => Schreibe();
    }
    public static void Schreibe()
    {
        var p = Environment.GetEnvironmentVariable("MM_ZAEHLER"); if (p is null) return;
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < N.Length; i++) if (N[i] > 0 || D[i] > 0) sb.Append(i).Append('\t').Append(N[i]).Append('\t').Append(D[i]).Append('\n');
        System.IO.File.WriteAllText(p, sb.ToString());
    }
    // Ersatzwert hinter ?? und _ =>
    public static T E<T>(int id, T v) { System.Threading.Interlocked.Increment(ref N[id]); return v; }
    // Stelle erreicht (fuer den Anteil)
    public static T S<T>(int id, T v) { System.Threading.Interlocked.Increment(ref D[id]); return v; }
    public static T A<T>(int id, T v) { System.Threading.Interlocked.Increment(ref N[id]); return v; }
    public static void C(int id) { System.Threading.Interlocked.Increment(ref N[id]); }
    public static bool T(int id, bool ok) { System.Threading.Interlocked.Increment(ref D[id]); if (!ok) System.Threading.Interlocked.Increment(ref N[id]); return ok; }
    public static T F<T>(int id, T v) { System.Threading.Interlocked.Increment(ref D[id]); if (System.Collections.Generic.EqualityComparer<T>.Default.Equals(v, default)) System.Threading.Interlocked.Increment(ref N[id]); return v; }
    public static TV G<TK, TV>(int id, IReadOnlyDictionary<TK, TV> d, TK k) { System.Threading.Interlocked.Increment(ref D[id]); if (d.TryGetValue(k, out var v)) return v; System.Threading.Interlocked.Increment(ref N[id]); return default; }
    public static TV G<TK, TV>(int id, IReadOnlyDictionary<TK, TV> d, TK k, TV sonst) { System.Threading.Interlocked.Increment(ref D[id]); if (d.TryGetValue(k, out var v)) return v; System.Threading.Interlocked.Increment(ref N[id]); return sonst; }
    public static TV G<TV>(int id, TV? w) where TV : struct { System.Threading.Interlocked.Increment(ref D[id]); if (w.HasValue) return w.Value; System.Threading.Interlocked.Increment(ref N[id]); return default; }
    public static TV G<TV>(int id, TV? w, TV sonst) where TV : struct { System.Threading.Interlocked.Increment(ref D[id]); if (w.HasValue) return w.Value; System.Threading.Interlocked.Increment(ref N[id]); return sonst; }
}
""");
Console.WriteLine($"{r.Liste.Count} Stellen, {aus.Count} ausgelassen");

class Umschreiber(HashSet<int> aus) : CSharpSyntaxRewriter
{
    public string Datei = "";
    public List<string> Liste = new();
    int Neu(string art, SyntaxNode n)
    {
        int id = Liste.Count;
        var zeile = n.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
        var text = string.Join(" ", n.ToString().Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
        if (text.Length > 160) text = art is "??" or "??=" ? "…" + text[^159..] : text[..160] + "…";
        Liste.Add($"{id}\t{art}\t{Datei}\t{zeile}\t{text}\t{(aus.Contains(id) ? "AUSGELASSEN" : "")}");
        return id;
    }
    static ExpressionSyntax P(string s) => SyntaxFactory.ParseExpression(s);
    static bool Geht(ExpressionSyntax e) => e is not (ThrowExpressionSyntax or ImplicitObjectCreationExpressionSyntax or CollectionExpressionSyntax or LambdaExpressionSyntax)
        && !e.IsKind(SyntaxKind.NullLiteralExpression) && !e.IsKind(SyntaxKind.DefaultLiteralExpression);
    static ExpressionSyntax Huelle(string fn, int id, ExpressionSyntax e) =>
        SyntaxFactory.InvocationExpression(P("global::__M." + fn),
            SyntaxFactory.ArgumentList(SyntaxFactory.SeparatedList(new[] { SyntaxFactory.Argument(P(id.ToString())), SyntaxFactory.Argument(e.WithoutTrivia()) }))).WithTriviaFrom(e);

    static bool Konstant(SyntaxNode n) => n.Ancestors().Any(a => a is AttributeSyntax or ParameterSyntax || a is FieldDeclarationSyntax fd && fd.Modifiers.Any(SyntaxKind.ConstKeyword) || a is LocalDeclarationStatementSyntax ld && ld.IsConst || a is CaseSwitchLabelSyntax or ConstantPatternSyntax);

    // Jeder Block bekommt einen Zaehler: so sieht man, was in ganzen Spielen nie laeuft
    public override SyntaxNode VisitBlock(BlockSyntax node)
    {
        var n = (BlockSyntax)base.VisitBlock(node);
        if (node.Statements.Count == 0) return n;
        int id = Neu("block", node);
        return aus.Contains(id) ? n : n.WithStatements(n.Statements.Insert(0, SyntaxFactory.ParseStatement($"global::__M.C({id}); ")));
    }
    public override SyntaxNode VisitIfStatement(IfStatementSyntax node)
    {
        var n = (IfStatementSyntax)base.VisitIfStatement(node);
        if (node.Statement is not BlockSyntax) { int id = Neu("dann", node.Statement); if (!aus.Contains(id)) n = n.WithStatement(SyntaxFactory.Block(SyntaxFactory.ParseStatement($"global::__M.C({id}); "), n.Statement)); }
        return n;
    }
    public override SyntaxNode VisitArrowExpressionClause(ArrowExpressionClauseSyntax node)
    {
        var n = (ArrowExpressionClauseSyntax)base.VisitArrowExpressionClause(node);
        bool wert = node.Parent is MethodDeclarationSyntax m && m.ReturnType.ToString() != "void" || node.Parent is PropertyDeclarationSyntax;
        if (!wert || !Geht(node.Expression) || Konstant(node)) return n;
        int id = Neu("pfeil", node.Parent);
        return aus.Contains(id) ? n : n.WithExpression(Huelle("A", id, n.Expression));
    }
    public override SyntaxNode VisitBinaryExpression(BinaryExpressionSyntax node)
    {
        if (!node.IsKind(SyntaxKind.CoalesceExpression)) return base.VisitBinaryExpression(node);
        var n = (BinaryExpressionSyntax)base.VisitBinaryExpression(node);
        if (Konstant(node) || !Geht(node.Right)) { Neu("??-ohne", node); return n; }
        int id = Neu("??", node);
        if (aus.Contains(id)) return n;
        return n.WithLeft(Huelle("S", id, n.Left)).WithRight(Huelle("E", id, n.Right)).WithTriviaFrom(n);
    }
    public override SyntaxNode VisitAssignmentExpression(AssignmentExpressionSyntax node)
    {
        var n = (AssignmentExpressionSyntax)base.VisitAssignmentExpression(node);
        if (!node.IsKind(SyntaxKind.CoalesceAssignmentExpression) || !Geht(node.Right)) return n;
        int id = Neu("??=", node);
        return aus.Contains(id) ? n : n.WithRight(Huelle("E", id, n.Right));
    }
    public override SyntaxNode VisitSwitchExpressionArm(SwitchExpressionArmSyntax node)
    {
        var n = (SwitchExpressionArmSyntax)base.VisitSwitchExpressionArm(node);
        if (node.Pattern is not DiscardPatternSyntax || Konstant(node) || !Geht(node.Expression)) return n;
        int id = Neu("_ =>", node.Parent);
        return aus.Contains(id) ? n : n.WithExpression(Huelle("E", id, n.Expression));
    }
    public override SyntaxNode VisitCatchClause(CatchClauseSyntax node)
    {
        var n = (CatchClauseSyntax)base.VisitCatchClause(node);
        int id = Neu("catch", node);
        if (aus.Contains(id)) return n;
        return n.WithBlock(n.Block.WithStatements(n.Block.Statements.Insert(0, SyntaxFactory.ParseStatement($"global::__M.C({id}); "))));
    }
    public override SyntaxNode VisitInvocationExpression(InvocationExpressionSyntax node)
    {
        var n = (InvocationExpressionSyntax)base.VisitInvocationExpression(node);
        if (Konstant(node)) return n;
        if (node.Expression is MemberAccessExpressionSyntax ma)
        {
            var name = ma.Name.Identifier.Text;
            var nm = (MemberAccessExpressionSyntax)n.Expression;
            if (name == "GetValueOrDefault" && ma.Name is not GenericNameSyntax)
            {
                int id = Neu("GetValueOrDefault", node);
                if (aus.Contains(id)) return n;
                var liste = new List<ArgumentSyntax> { SyntaxFactory.Argument(P(id.ToString())), SyntaxFactory.Argument(nm.Expression.WithoutTrivia()) };
                liste.AddRange(n.ArgumentList.Arguments);
                return SyntaxFactory.InvocationExpression(P("global::__M.G"), SyntaxFactory.ArgumentList(SyntaxFactory.SeparatedList(liste))).WithTriviaFrom(n);
            }
            if (name == "TryGetValue")
            {
                int id = Neu("TryGetValue", node.Parent is ExpressionSyntax p ? p : node);
                return aus.Contains(id) ? n : Huelle("T", id, n);
            }
            if (name is "FirstOrDefault" or "SingleOrDefault" or "LastOrDefault")
            {
                int id = Neu(name, node);
                return aus.Contains(id) ? n : Huelle("F", id, n);
            }
        }
        return n;
    }
}
