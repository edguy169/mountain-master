using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Red5F;

/// <summary>"Wo noch" zu F14: Angaben mit Vorgabewert, die von keinem Aufruf je mitgegeben werden.</summary>
public static class Vorgaben
{
    public static void Lauf(CSharpCompilation c, string aus)
    {
        var aufrufe = new Dictionary<ISymbol, int>(SymbolEqualityComparer.Default);
        var gegeben = new HashSet<string>();
        foreach (var baum in c.SyntaxTrees)
        {
            var m = c.GetSemanticModel(baum);
            foreach (var a in baum.GetRoot().DescendantNodes().OfType<InvocationExpressionSyntax>())
            {
                var info = m.GetSymbolInfo(a);
                if ((info.Symbol ?? info.CandidateSymbols.FirstOrDefault()) is not IMethodSymbol s) continue;
                s = (s.ReducedFrom ?? s).OriginalDefinition;
                aufrufe[s] = aufrufe.GetValueOrDefault(s) + 1;
                int i = 0;
                foreach (var arg in a.ArgumentList.Arguments)
                {
                    var name = arg.NameColon?.Name.Identifier.Text ?? (i < s.Parameters.Length ? s.Parameters[i].Name : "");
                    gegeben.Add(s.ToDisplayString() + "|" + name); i++;
                }
            }
        }
        var zeilen = new List<string>(); int alle = 0;
        foreach (var baum in c.SyntaxTrees.Where(Quelle.Zaehlt))
        {
            var m = c.GetSemanticModel(baum);
            foreach (var d in baum.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>())
            {
                var s = m.GetDeclaredSymbol(d);
                foreach (var p in s.Parameters.Where(p => p.HasExplicitDefaultValue))
                {
                    alle++;
                    int n = aufrufe.GetValueOrDefault(s);
                    if (n > 0 && !gegeben.Contains(s.ToDisplayString() + "|" + p.Name)) zeilen.Add($"{Quelle.Zeile(d)}\t{s.ContainingType.Name}.{s.Name}\t{p.Name}\t{n} Aufrufe");
                }
            }
        }
        File.WriteAllLines(aus, zeilen);
        Console.WriteLine($"{alle} Angaben mit Vorgabewert, davon {zeilen.Count} bei keinem Aufruf mitgegeben");
    }
}
