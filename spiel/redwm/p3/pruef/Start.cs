using System.Globalization;
using MountainMaster.Kern;
namespace Pruef;

// dotnet run -c Release -- <befehl> [--ab N] [--zahl N] [--bis JAHR] [--leute N] [--repo PFAD]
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
            case "welt": Lauf.Welt(); break;
            case "frist": Frist.Lauf(); break;
            case "orga": Orga.Lauf(); break;
            case "urlaub": Urlaub.Lauf(); break;
            case "ende": Ende.Lauf(); break;
            case "erbe": Erbe.Lauf(); break;
            case "kind": Kind.Lauf(); break;
            case "laden": Laden.Lauf(); break;
            case "tote": Tote.Lauf(); break;
            case "naht": Naht.Lauf(); break;
            case "umzug": Umzug.Lauf(); break;
            case "ohr": Ohr.Lauf(); break;
            case "nachfolge": Nachfolge.Lauf(); break;
            default: Console.WriteLine("welt"); return 2;
        }
        return 0;
    }
}
