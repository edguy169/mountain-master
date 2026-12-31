using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Notfall;

/// <summary>S4.4: Notfälle in einer Expedition. Hilfe kommt aus den eigenen Lagern, und wer oben liegt, wird hinuntergetragen oder geholt.</summary>
public static class ExpeditionsnotTests
{
    private const string Guggi = "ROUTE_JUNGFRAU_GUGGI_ROUTE"; private static readonly DateOnly Tag = new(1966, 7, 1);

    /// <summary>Eine Expedition an der Jungfrau.</summary>
    private static Spielkern Neu(long saat, int zahl, int jahr, out Expedition x, int spieler = -1, string? land = null)
    {
        var k = KletterHilfe.Neu(saat); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(jahr, saat); k.LandDerSeite = land; var tag = new DateOnly(jahr, 7, 1); var l = new List<Mitglied>(); int i = -1;
        foreach (var kl in k.Zufallsteam(Guggi, zahl, jahr, Vorlagenstufe.SehrGut)) { i++; k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, tag, 2300); var a = Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"); var m = Mitglied.Von(k.Geher(kl.Nummer, a, 6), k.Eigenschaften, k.Welt); l.Add(new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = Zielgewicht.Gross, Spieler = i == spieler }); l[^1].Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3); }
        var ht = new HashSet<int>(); var v = k.PlaneExpedition(l[0].Nummer, l, ht, Kern.Linien.Linie.Aus(k.Gelaende!.Route(Guggi)!), tag) ?? throw new PruefungFehlt("kein Plan"); x = k.BeginneExpedition(v, l, ht, l[0].Nummer, tag, 40, 2); return k;
    }

    [Pruefung("test")]
    public static void Wer_im_Lager_liegt_wird_hinuntergetragen_oder_geholt()
    {
        int getragen = 0, geholt = 0, tot = 0, n = 0; foreach (var (jahr, land) in new[] { (1966, "China"), (1985, (string?)null) }) for (int s = 1; s <= 4; s++)
        {
            using var k = Neu(s, 12, jahr, out var x, land: land); Expeditionsteilnehmer? wer = null; for (int i = 0; i < 25 && x.Stand == Expeditionsstand.Laeuft && wer is null; i++) { k.RechneTagMitNotfall(); wer = x.Da.Where(l => l.Wo > 0 && l.Nummer != x.Leiter).OrderByDescending(l => l.Wo).FirstOrDefault(); } if (wer is null) continue;
            n++; int wo = wer.Wo; k.Koerperregeln.Verletze(wer.M.Koerper, Zustandsart.Beinbruch, Stufe.SehrSchwer); var t = k.BisInsLagerDarunter(wo, true)!.Value; Ist.Wahr(t.Helfer is >= 3 and <= 6 && t.Stunden > 0, "so viele braucht es"); int vorher = x.Ereignisse.Count; int tage = 0; while (tage < 12 && x.Stand == Expeditionsstand.Laeuft && wer.Da && wer.Wo > 0) { k.RechneTagMitNotfall(); tage++; }
            var e = x.Ereignisse.Skip(vorher).Select(y => y.Kennung[5..]).Where(y => y is "wird_getragen" or "gerettet" or "hilfe_gerufen" or "rettung_da" or "tot" or "heimgehen").ToArray(); Console.WriteLine($"       {jahr} {k.Rettungsdienst.Stufe}: Lager {wo}, braucht {t.Helfer} Leute und {t.Stunden:0} h, nach {tage} Tagen {(wer.M.Lebt ? wer.Heim ? "geholt oder heim" : "in Lager " + wer.Wo : "tot")}: {string.Join(" ", e)}, Einsätze {k.Einsaetze.Count}");
            if (e.Contains("wird_getragen")) getragen++; if (e.Contains("rettung_da")) geholt++; if (!wer.M.Lebt) tot++; Ist.Wahr(!wer.M.Lebt || wer.Wo == 0 || wer.Heim || x.Stand != Expeditionsstand.Laeuft, "er liegt nicht ewig oben"); if (jahr == 1966) Ist.Gleich(0, k.Einsaetze.Count, "in Tibet kommt niemand");
            string text = JsonSerializer.Serialize(k.Speicherstand()); using var b = KletterHilfe.Neu(1); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); Ist.Gleich(text, JsonSerializer.Serialize(b.Speicherstand()), "geladen und wieder gespeichert ist dasselbe");
        }
        Console.WriteLine($"       {n} Notfälle, {getragen} getragen, {geholt} geholt, {tot} tot"); Ist.Wahr(n >= 5 && getragen + geholt >= n - 2 && getragen > 0, "die meisten werden hinuntergebracht");
    }

    [Pruefung("test")]
    public static void Aus_den_Lagern_kommt_Hilfe_und_eine_Suche()
    {
        int notfaelle = 0, kamen = 0; for (int s = 1; s <= 10 && kamen < 3; s++)
        {
            using var k = Neu(s + 20, 14, 1966, out var x, 1, "China"); x.Funk = s % 2 == 0; for (int tag = 0; tag < 30 && x.Stand == Expeditionsstand.Laeuft; tag++)
            {
                var a = x.Vorschlag(); var t = k.BeginneEtappe(a); if (t is null) { k.RechneTagMitNotfall(a); continue; } t.Spielweise = Spielweise.Ueberspringen; Ist.Wahr(t.Rettung!.Andere.OfType<Lagerhelfer>().Any(), "die Lager gehören dazu"); for (int i = 0; i < 3; i++) t.Schritt(); var g = t.Gruppen[0]; if (t.Fertig || !g.Lebende.Any()) { t.Laufe(); k.RechneTagMitNotfall(a); continue; }
                var wer = g.Lebende.Last(); k.Koerperregeln.Verletze(wer.Koerper, Zustandsart.Beinbruch, Stufe.SehrSchwer); int n = 0; while (!t.Fertig) { t.Laufe(200); Ist.Wahr(++n < 100, "hört auf"); } notfaelle++; bool da = t.Notmeldungen.Any(m => m.Schluessel == "notfall.helfer_da"); if (da) kamen++; int nr = wer.Nummer;
                Console.WriteLine($"       {(x.Funk ? "mit" : "ohne")} Funk, {g.Leute.Count} Leute, {string.Join(" ", t.Gruppen.Select(q => q.Stand))}: " + string.Join(" ", t.Ereignisse.Where(e => e.Art.Gruppe == Ereignisgruppe.Not).Select(e => e.Kennung[5..]).Concat(t.Notmeldungen.Select(e => e.Schluessel[8..])))); foreach (var q in t.Gruppen) Ist.Wahr(q.Stand is Gruppenstand.Unten or Gruppenstand.AmZiel or Gruppenstand.AlleTot or Gruppenstand.Gerettet, "endet mit " + q.Stand);
                k.RechneTagMitNotfall(a); Ist.Wahr(x.Leute.Count(l => l.Nummer == nr) == 1, "er ist noch in der Liste"); break;
            }
        }
        Console.WriteLine($"       {notfaelle} Notfälle auf Etappen, {kamen} mal kamen Leute aus den Lagern"); Ist.Wahr(kamen > 0, "aus den Lagern kommt Hilfe");
        // Alle verletzt, kein Funk, niemand kann Hilfe holen: Sie werden überfällig, und die Leute aus den Lagern suchen sie (P178)
        int ueberfaellig = 0, gesucht = 0, gefunden = 0; for (int s = 1; s <= 10 && gefunden < 2; s++)
        {
            using var k = Neu(s + 20, 14, 1966, out var x, 1, "China"); x.Funk = false; for (int tag = 0; tag < 30 && x.Stand == Expeditionsstand.Laeuft; tag++)
            {
                var a = x.Vorschlag(); var t = k.BeginneEtappe(a); if (t is null) { k.RechneTagMitNotfall(a); continue; } t.Spielweise = Spielweise.Ueberspringen; for (int i = 0; i < 3; i++) t.Schritt(); var g = t.Gruppen[0]; if (t.Fertig || g.Lebende.Count() is 0 or > 8) { t.Laufe(); k.RechneTagMitNotfall(a); continue; }
                foreach (var m in g.Lebende) k.Koerperregeln.Verletze(m.Koerper, Zustandsart.Beinbruch, Stufe.Schwer); int n = 0; while (!t.Fertig) { t.Laufe(200); Ist.Wahr(++n < 100, "hört auf"); } bool E(string e) => t.Ereignisse.Any(y => y.Kennung == e); if (E("berg.vermisst")) ueberfaellig++; if (E("berg.suche")) gesucht++; if (E("berg.gefunden_lebend") || E("berg.gefunden_tot")) gefunden++;
                Console.WriteLine($"       überfällig, {g.Leute.Count} Leute, {string.Join(" ", t.Gruppen.Select(q => q.Stand))}: " + string.Join(" ", t.Ereignisse.Where(e => e.Art.Gruppe == Ereignisgruppe.Not).Select(e => e.Kennung[5..]).Concat(t.Notmeldungen.Select(e => e.Schluessel[8..])))); k.RechneTagMitNotfall(a); break;
            }
        }
        Ist.Wahr(ueberfaellig > 0 && gesucht > 0 && gefunden > 0, $"überfällig {ueberfaellig}, gesucht {gesucht}, gefunden {gefunden}");
    }
}
