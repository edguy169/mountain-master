using Red5F;
Console.OutputEncoding = System.Text.Encoding.UTF8;
switch (args.Length > 0 ? args[0] : "")
{
    case "probe": Probe0.Lauf(); return 0;
    case "verstelle": Verstelle.Lauf(args[1], int.Parse(args[2]), args[3], int.Parse(args[4]), int.Parse(args[5]), int.Parse(args[6])); return 0;
    case "natur": Natur.Lauf(args[1], int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4]), args[5], args.Length > 6 ? int.Parse(args[6]) : 900); return 0;
    case "ladbar": Ladbar.Lauf(args[1], int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4])); return 0;
    case "kaputt": Kaputt.Lauf(int.Parse(args[1])); return 0;
    case "kgleich": KGleich.Lauf(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4])); return 0;
    case "nach": Nach.Lauf(args[1]); return 0;
    case "titel": KGleich.Titel(int.Parse(args[1]), args[2], int.Parse(args[3]), int.Parse(args[4])); return 0;
    case "unter": KGleich.Unterschied(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3])); return 0;
    case "route": Repro.Route(int.Parse(args[1]), int.Parse(args[2])); return 0;
    case "wuerfeln": Repro.Wuerfeln(int.Parse(args[1]), int.Parse(args[2])); return 0;
    case "szene": Repro.Szene(int.Parse(args[1])); return 0;
    case "knopf": Repro.Knopf(int.Parse(args[1])); return 0;
    case "tote": Repro.Tote(int.Parse(args[1])); return 0;
    case "nacht": Repro.Nacht(int.Parse(args[1])); return 0;
    case "depot": Repro.Depot(int.Parse(args[1])); return 0;
    case "seil": Repro.Seil(int.Parse(args[1])); return 0;
    case "lagerweg": Repro.Lagerweg(int.Parse(args[1])); return 0;
    case "sturmseil": Repro.Sturmseil(int.Parse(args[1])); return 0;
    case "schreck": Repro.Schreck(int.Parse(args[1])); return 0;
    case "schreck2": Repro.Schreck2(int.Parse(args[1])); return 0;
    case "aussicht": Repro.Aussicht(); return 0;
    case "rast": Repro.Rast(); return 0;
    case "abfrage": Repro.Abfrage(int.Parse(args[1]), int.Parse(args[2])); return 0;
    case "klickvergleich": Repro.Klickvergleich(int.Parse(args[1]), int.Parse(args[2])); return 0;
    case "bericht": Repro.Berichtfrei(int.Parse(args[1]), int.Parse(args[2])); return 0;
    case "nachlauf": Repro.Nachlauf(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3])); return 0;
    case "ladebei": Repro.Ladebei(int.Parse(args[1]), int.Parse(args[2]), args[3]); return 0;
    case "spur": Repro.Spur(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3])); return 0;
    case "fuehrung": Repro.Fuehrung(int.Parse(args[1])); return 0;
    case "aufbruch": Repro.Aufbruch(args[1], int.Parse(args[2]), int.Parse(args[3])); return 0;
    case "bringe": BilanzTest.Bringe(int.Parse(args[1]), int.Parse(args[2])); return 0;
    case "gleich": Gleich.Lauf(args[1], int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4]), args.Length > 5); return 0;
    default: Console.WriteLine("probe | speichern"); return 2;
}
