using MountainMaster.Tests;

var arg = args.ToList();
string Opt(string n, string d = null) { int i = arg.IndexOf(n); return i >= 0 && i + 1 < arg.Count ? arg[i + 1] : d; }
Ort.Wurzel(Opt("--repo", "."));
int ab = int.Parse(Opt("--ab", "0")), zahl = int.Parse(Opt("--zahl", "10"));
switch (arg.Count > 0 ? arg[0] : "")
{
    case "summen": Red5.Summen.Lauf(ab, zahl, arg.Contains("--alles")); break;
    case "zwilling": Red5.ZwillingLauf.Lauf(ab, zahl, arg.Contains("--abenteuer"), Opt("--gebiet"), arg.Contains("--ohne")); break;
    case "teilen": Red5.Teilen.Lauf(ab, zahl, arg.Contains("--alles")); break;
    case "wechsel": Red5.Wechsel.Lauf(ab, zahl); break;
    case "kombi": Red5.Kombi.Lauf(ab, zahl); break;
    case "stil": Red5.StilProbe.Lauf(ab, zahl); break;
    case "umbau": Red5.Umbau.Lauf(ab, zahl); break;
    case "abbrechen": Red5.Abbrechen.Lauf(ab, zahl); break;
    case "wand": Red5.WandProbe.Lauf(ab, zahl); break;
    case "einzel": Red5.Einzel.Lauf(ab, zahl); break;
    case "tod": Red5.Tod.Lauf(ab, zahl); break;
    case "steine": Red5.Steine.Lauf(ab, zahl); break;
    case "vermisst": Red5.Vermisst.Lauf(ab, zahl); break;
    case "krise": Red5.Krise.Lauf(ab, zahl); break;
    case "abbruch": Red5.Abbruch.Lauf(ab, zahl); break;
    case "klickwechsel": Red5.Klickwechsel.Lauf(ab, zahl, args.Contains("--leer")); break;
    case "abent": Red5.Abent.Lauf(ab, zahl); break;
    case "erbe": Red5.Erbe.Lauf(ab, zahl); break;
    case "wieder": Red5.Wieder.Lauf(ab, zahl, arg.Contains("--allein")); break;
    case "entfernt": Red5.Entfernt.Lauf(ab, zahl, arg.Contains("--tod")); break;
    default: Console.WriteLine("Befehle: summen"); break;
}
