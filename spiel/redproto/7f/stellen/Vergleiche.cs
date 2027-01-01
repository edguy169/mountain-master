using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Red5F;

/// <summary>Liste 3: jeder Größenvergleich (kleiner, größer, Muster) außerhalb von Karriere und Kindheit.</summary>
public static class Vergleiche
{
    public static void Lauf(CSharpCompilation c, string aus)
    {
        var zeilen = new List<string>();
        foreach (var baum in c.SyntaxTrees.Where(Quelle.Zaehlt))
        {
            foreach (var n in baum.GetRoot().DescendantNodes())
            {
                string art = null;
                if (n is BinaryExpressionSyntax b && b.Kind() is SyntaxKind.LessThanExpression or SyntaxKind.LessThanOrEqualExpression or SyntaxKind.GreaterThanExpression or SyntaxKind.GreaterThanOrEqualExpression) art = b.OperatorToken.Text;
                else if (n is RelationalPatternSyntax r) art = "muster " + r.OperatorToken.Text;
                if (art is null) continue;
                if (n.Ancestors().Any(a => a is ForStatementSyntax f && f.Condition != null && f.Condition.Span.Contains(n.Span))) art = "for " + art;
                // das kleinste umgebende Stück, das man lesen kann
                SyntaxNode um = n; while (um.Parent is ExpressionSyntax or PatternSyntax or ArgumentSyntax or ArgumentListSyntax or SwitchExpressionArmSyntax or CasePatternSwitchLabelSyntax) um = um.Parent;
                string text = n is RelationalPatternSyntax ? um.ToString() : n.ToString();
                zeilen.Add(string.Join("\t", Quelle.Zeile(n), Quelle.In(n), art, Quelle.Einzeilig(text, 140), Quelle.Einzeilig(um.ToString(), 220)));
            }
        }
        File.WriteAllLines(aus, zeilen);
        Console.WriteLine($"{zeilen.Count} Vergleiche, davon {zeilen.Count(z => z.Split('\t')[2].StartsWith("for "))} Schleifenbedingungen");
    }
}
