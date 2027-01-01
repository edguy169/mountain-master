using Red5F;
Console.OutputEncoding = System.Text.Encoding.UTF8;
switch (args.Length > 0 ? args[0] : "")
{
    case "verstelle": Verstelle.Lauf(args[1], int.Parse(args[2]), args[3], int.Parse(args[4]), int.Parse(args[5]), int.Parse(args[6])); return 0;
    case "natur": Natur.Lauf(args[1], int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4]), args[5], args.Length > 6 ? int.Parse(args[6]) : 900); return 0;
    case "ladbar": Ladbar.Lauf(args[1], int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4])); return 0;
    case "kaputt": Kaputt.Lauf(int.Parse(args[1])); return 0;
    case "messen": Messen.Lauf(args[1], int.Parse(args[2]), int.Parse(args[3])); return 0;
    case "route": Repro.Route(int.Parse(args[1]), int.Parse(args[2])); return 0;
    case "wuerfeln": Repro.Wuerfeln(int.Parse(args[1]), int.Parse(args[2])); return 0;
    case "depot": Repro.Depot(int.Parse(args[1])); return 0;
    case "nacht": Repro.Nacht(int.Parse(args[1])); return 0;
    case "seil": Repro.Seil(int.Parse(args[1])); return 0;
    case "lagerweg": Repro.Lagerweg(int.Parse(args[1])); return 0;
    case "sturmseil": Repro.Sturmseil(int.Parse(args[1])); return 0;
    case "schreck": Repro.Schreck(int.Parse(args[1])); return 0;
    case "schreck2": Repro.Schreck2(int.Parse(args[1])); return 0;
    case "aussicht": Repro.Aussicht(); return 0;
    case "abfrage": Repro.Abfrage(int.Parse(args[1]), int.Parse(args[2])); return 0;
    case "fuehrung": Repro.Fuehrung(int.Parse(args[1])); return 0;
    case "aufbruch": Repro.Aufbruch(args[1], int.Parse(args[2]), int.Parse(args[3])); return 0;
    case "bericht": Repro.Berichtfrei(int.Parse(args[1]), int.Parse(args[2])); return 0;
    case "zelte": Zelte.Lauf(int.Parse(args[1])); return 0;
    case "knapp": Knapp.Lauf(int.Parse(args[1])); return 0;
    case "stoss": Stoss.Lauf(args[1], int.Parse(args[2]), int.Parse(args[3]), args[4]); return 0;
    case "totplan": TotPlan.Lauf(int.Parse(args[1])); return 0;
    case "totplan2": TotPlan2.Lauf(int.Parse(args[1]), args[2]); return 0;
    case "such": Such.Lauf(int.Parse(args[1])); return 0;
    case "medizin": Medizin.Lauf(int.Parse(args[1])); return 0;
    case "anmarsch": for (int i = 0; i < int.Parse(args[1]); i++) { try { Laeufe.Anmarsch(i, (k, w) => { }); } catch (Exception e) { var x = e; while (x.InnerException is not null) x = x.InnerException; Console.WriteLine($"{i}: {x.GetType().Name} {x.Message} {string.Join(" < ", new System.Diagnostics.StackTrace(x, true).GetFrames().Take(6).Select(f => f.GetMethod()?.Name + ":" + f.GetFileLineNumber()))}"); } } return 0;
    case "konstrukt": return Konstrukt.Lauf();
    case "toeten": return Toete.Lauf(args[1], int.Parse(args[2]), int.Parse(args[3]));
    case "notlade": Notlade.Lauf(int.Parse(args[1])); return 0;
    case "trennen": Nachpruefen.Trennen(int.Parse(args[1])); return 0;
    case "laden": Nachpruefen.Laden(int.Parse(args[1]), int.Parse(args[2])); return 0;
    case "gleich": Gleich.Lauf(args[1], int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4]), args.Length > 5); return 0;
    default: Console.WriteLine("verstelle | gleich | natur"); return 2;
}
