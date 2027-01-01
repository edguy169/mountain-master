using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Red5F;

/// <summary>Alle veränderlichen Felder aller Klassen des Kerns (ohne Karriere und Kindheit) und wo sie beschrieben werden.</summary>
public static class Felder
{
    private static bool Behaelter(ITypeSymbol t) => t is IArrayTypeSymbol || t.Name is "List" or "Dictionary" or "HashSet" or "SortedDictionary" or "SortedSet" or "Queue" or "Stack" or "IList" or "IDictionary" or "ICollection" or "ISet" or "PriorityQueue" or "SortedList" or "JsonObject" or "JsonArray";
    public static void Lauf(CSharpCompilation c, string datei)
    {
        var felder = new Dictionary<ISymbol, (string typ, string art, string ort)>(SymbolEqualityComparer.Default);
        foreach (var baum in c.SyntaxTrees.Where(Quelle.Zaehlt))
        {
            var m = c.GetSemanticModel(baum);
            foreach (var td in baum.GetRoot().DescendantNodes().OfType<TypeDeclarationSyntax>())
            {
                var t = m.GetDeclaredSymbol(td);
                foreach (var mem in t.GetMembers())
                {
                    if (mem.IsStatic || !mem.DeclaringSyntaxReferences.Any(r => r.SyntaxTree == baum && td.Span.Contains(r.Span))) continue;
                    if (mem is IFieldSymbol f && !f.IsImplicitlyDeclared && !f.IsConst)
                    {
                        if (!f.IsReadOnly || Behaelter(f.Type)) felder[f] = (f.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat), f.IsReadOnly ? "fester Behälter" : "Feld", Quelle.Zeile(f.DeclaringSyntaxReferences[0].GetSyntax()));
                    }
                    else if (mem is IPropertySymbol p && p.ContainingType.TypeKind != TypeKind.Interface && !p.IsAbstract)
                    {
                        // nur selbst verwaltete Eigenschaften, die ein eigenes Feld haben
                        var hat = p.ContainingType.GetMembers().OfType<IFieldSymbol>().Any(x => SymbolEqualityComparer.Default.Equals(x.AssociatedSymbol, p));
                        if (!hat) continue;
                        bool setzbar = p.SetMethod is { IsInitOnly: false };
                        if (setzbar || Behaelter(p.Type)) felder[p] = (p.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat), setzbar ? "Eigenschaft" : "fester Behälter", Quelle.Zeile(p.DeclaringSyntaxReferences[0].GetSyntax()));
                    }
                    else if (mem is IEventSymbol) continue;
                }
                // Felder aus dem Kopf einer Klasse (primary constructor), die im Inneren weiter benutzt werden, sind fest und zählen nicht
            }
        }
        // Schreibstellen
        var schreibt = new Dictionary<ISymbol, List<string>>(SymbolEqualityComparer.Default);
        var liest = new Dictionary<ISymbol, List<string>>(SymbolEqualityComparer.Default);
        foreach (var baum in c.SyntaxTrees)
        {
            var m = c.GetSemanticModel(baum);
            foreach (var n in baum.GetRoot().DescendantNodes().OfType<SimpleNameSyntax>())
            {
                var s = m.GetSymbolInfo(n).Symbol?.OriginalDefinition; if (s is null || !felder.ContainsKey(s)) continue;
                ExpressionSyntax e = n; if (n.Parent is MemberAccessExpressionSyntax ma && ma.Name == n) e = ma; else if (n.Parent is MemberBindingExpressionSyntax mb) e = mb;
                bool schreib = false; var p = e.Parent;
                if (p is AssignmentExpressionSyntax a && a.Left == e) schreib = true;
                else if (p is PrefixUnaryExpressionSyntax u1 && (u1.IsKind(SyntaxKind.PreIncrementExpression) || u1.IsKind(SyntaxKind.PreDecrementExpression))) schreib = true;
                else if (p is PostfixUnaryExpressionSyntax u2 && (u2.IsKind(SyntaxKind.PostIncrementExpression) || u2.IsKind(SyntaxKind.PostDecrementExpression))) schreib = true;
                else if (p is ElementAccessExpressionSyntax ea && ea.Expression == e && (ea.Parent is AssignmentExpressionSyntax a2 && a2.Left == ea || ea.Parent is PostfixUnaryExpressionSyntax or PrefixUnaryExpressionSyntax)) schreib = true;
                else if (p is MemberAccessExpressionSyntax m2 && m2.Expression == e && m2.Parent is InvocationExpressionSyntax && m2.Name.Identifier.Text is "Add" or "Remove" or "Clear" or "AddRange" or "RemoveAll" or "RemoveAt" or "Insert" or "UnionWith" or "ExceptWith" or "IntersectWith" or "Enqueue" or "Dequeue" or "Push" or "Pop" or "TryAdd" or "Sort" or "RemoveRange" or "Reverse" or "RemoveWhere") schreib = true;
                else if (p is ArgumentSyntax ar && !ar.RefKindKeyword.IsKind(SyntaxKind.None)) schreib = true;
                else if (p is TupleExpressionSyntax || p is ArgumentSyntax { Parent: TupleExpressionSyntax }) { var tu = p.AncestorsAndSelf().OfType<TupleExpressionSyntax>().First(); if (tu.Parent is AssignmentExpressionSyntax at && at.Left == tu) schreib = true; }
                var ctor = e.Ancestors().Any(x => x is ConstructorDeclarationSyntax);
                bool init = e.Parent?.Parent is InitializerExpressionSyntax && p is AssignmentExpressionSyntax;
                var d = schreib ? schreibt : liest; if (!d.TryGetValue(s, out var l)) d[s] = l = new();
                l.Add($"{Quelle.Zeile(n)} {Quelle.In(n)}{(ctor ? " [ctor]" : "")}{(init ? " [init]" : "")}");
            }
        }
        using var w = new StreamWriter(datei);
        foreach (var (s, (typ, art, ort)) in felder.OrderBy(x => x.Key.ContainingType.ToDisplayString()).ThenBy(x => x.Key.Name))
        {
            // Name wie in der Ablaufprüfung: Klasse (mit äußeren Klassen).Feld
            string Name(INamedTypeSymbol t) => (t.ContainingType is null ? "" : Name(t.ContainingType) + "+") + t.Name + (t.TypeArguments.Length > 0 ? "<" + string.Join(",", t.TypeArguments.Select(a => a.Name)) + ">" : "");
            w.WriteLine(string.Join("\t", Name(s.ContainingType) + "." + s.Name, typ, art, ort, string.Join(" | ", schreibt.GetValueOrDefault(s) ?? new()), string.Join(" | ", liest.GetValueOrDefault(s) ?? new())));
        }
        Console.WriteLine($"{felder.Count} Felder");
    }
}
