using System.Globalization;
namespace Pruef;

// dotnet bin/Release/net10.0/pruef.dll <befehl> --repo PFAD ...
public static class Start
{
    public static string[] A;
    public static string Opt(string n, string d = null) { int i = Array.IndexOf(A, n); return i >= 0 && i + 1 < A.Length ? A[i + 1] : d; }
    public static int Zahl(string n, int d) => int.Parse(Opt(n, d.ToString()));
    public static int Main(string[] args)
    {
        A = args; CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        switch (args.Length > 0 ? args[0] : "")
        {
            case "leben": Leben.Lauf(); break; case "heimat": Heimatp.Lauf(); break; case "lohn": Lohnp.Lauf(); break; case "ausr": Ausr.Lauf(); break; case "nahfern": Nahfern.Lauf(); break; case "fern": Fernp.Lauf(); break; case "reise": Reisep.Lauf(); break; case "wetter": Wetterp.Lauf(); break; case "abstieg": Abstieg.Lauf(); break; case "jahre": Jahre.Lauf(); break;
            default: Console.WriteLine("leben"); return 2;
        }
        return 0;
    }
}
