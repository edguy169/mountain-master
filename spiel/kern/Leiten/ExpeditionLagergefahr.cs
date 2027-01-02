using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

// Bleiben oder hinunter (EICHEN-Q): Auch im Zelt und auf dem Abstieg fragt sich jeder, wie gefährlich es heute ist, mit derselben Gefahr und derselben Grenze wie auf dem Weg hinauf
public sealed partial class Expedition
{
    /// <summary>Wer in einem Lager sagt, ob sie bleiben: der Leiter, wenn er dort ist oder Funk hat, sonst der, der Gefahren dort am besten einschätzt.</summary>
    private Expeditionsteilnehmer WerSagtEs(int wo) => Funk || Chef.Wo == wo ? Chef : Da.Where(x => x.Wo == wo).MaxBy(x => x.M.Koerper.Koennen(Faehigkeit.Risiko) - (x.Hochtraeger ? .5 : 0)) ?? Chef;
    /// <summary>Wie oft es einen heute dort im Zelt erwischt, so wie er es sieht.</summary>
    /// <param name="schneeCm">So viel Schnee erwarten sie noch.</param>
    private double ImZelt(Person p, int wo, double schneeCm = 0) => wo <= 0 ? 0 : Math.Min(1, Math.Max(Berg.LagerDroht(Lager[wo].Feld, Heute), schneeCm > 0 ? Berg.LagerDroht(Lager[wo].Feld, Heute, schneeCm) : 0) * Berg.Sieht(p[Faehigkeit.Risiko]));
    /// <summary>
    /// Wie viel Schnee nach der Vorhersage bis übermorgen noch fällt. Wie viel ein schlechter Tag hier bringt, wissen sie von den schlechten Tagen der letzten drei Wochen. Danach ist es zu spät, dann ist auch der Weg hinunter gefährlich.
    /// ANNAHME: Gab es noch keinen, rechnen sie mit 20 cm.
    /// </summary>
    private double ErwarteterSchnee(Expeditionsteilnehmer wer, int wo)
    {
        int schlecht = Berg.Vorhersage(Heute, 3, wer.M.Koerper.Koennen(Faehigkeit.Risiko)).Skip(1).Count(x => x != Phase.Gut); if (schlecht == 0) return 0;
        double cm = 0; int tage = 0; for (int i = 1; i <= 21; i++) if (Berg.Wetter(Heute.AddDays(-i)) != Phase.Gut) { cm += Berg.NeuschneeCm(Lager[wo].Feld, Heute.AddDays(-i)); tage++; }
        return schlecht * (tage == 0 ? 20 : cm / tage);
    }
    /// <summary>Dasselbe für den Weg von einem Lager hinunter in ein anderes.</summary>
    private double AufDemAbstieg(Person p, int von, int bis)
    {
        double heil = 1; for (int i = von; i > bis; i--) { var b = Berg.Etappe(i - 1, Heute, false); heil *= 1 - Math.Min(1, (b.Her?.Droht.Sum() ?? b.Chance * .4) * Berg.Sieht(p[Faehigkeit.Risiko]) * Gemerkt(b, p.Nummer)); } return 1 - heil;
    }
    private bool ZuViel(Expeditionsteilnehmer x, Person p, double chance, int wo) => E.Gefahr(p, new Moeglichkeit(Was.Weiter) { Chance = chance, Wetter = Bergwetter.Gut }) > E.Grenze(p, Umstand(x, Math.Min(wo, Letztes), UeberHalb(Math.Min(wo, Letztes))));
    /// <summary>Muss er heute hinunter, egal wie gefährlich der Weg ist? Krank, verletzt, einen ganzen Tag ohne Essen oder so ausgezehrt, dass er sonst nicht mehr hinunterkommt.</summary>
    private bool DraengtHinunter(Expeditionsteilnehmer x) => MussHinunter(x) && !HaeltDurch(x) || x.OhneEssen >= 1 || x.M.Koerper.Hoehenkrankheit >= P.Hoehe.Kopfweh || Schwer(x) || Koerperregeln.Schlimmste(x.M.Koerper) >= Stufe.Mittel || x.Erkundet is not null;

    private const double LeerImWind = .1;
    /// <summary>Im Orkan ist der Weg hinunter oft gefährlicher als ein weiterer Tag im Zelt. Hat er bis zum nächsten angesagten Tag ohne Sturm noch genug Kraft übrig, wartet er ihn ab. Hinunter kostet dann auch weniger als gegen den Wind.</summary>
    private bool HaeltDurch(Expeditionsteilnehmer x)
    {
        if (Berg.Wetter(Heute) == Phase.Gut || x.Wo <= 0) return false; var v = Berg.Vorhersage(Heute, 4, Chef.M.Koerper.Koennen(Faehigkeit.Risiko)); int tage = 1; while (tage < v.Count && v[tage] == Phase.Sturm) tage++; if (tage >= v.Count) return false;
        // Wer völlig leer ist, den wirft der Wind dort sicher um. Ein, zwei Tage im Zelt überlebt er eher. ANNAHME: ab einem Zehntel Gefahr für ihn selbst auf dem ersten Stück
        if (tage <= 2 && Lager[x.Wo].Steht && Droht(x, Berg.Etappe(x.Wo - 1, Heute, false), 9, 1, Richtung.Hinunter, x.M.Koerper.Koennen(Faehigkeit.Risiko)) is { Chance: >= LeerImWind }) return true;
        return x.M.Koerper.Energie - tage * K.FestsitzenKostet(x.M.Koerper, new Rastplatz(Platzart.Zelt), HoeheVon(x.Wo), Lager[Math.Min(x.Wo, Letztes)].Flaschen >= JeNacht) >= Basislager.BleibtUebrig;
    }

    /// <summary>
    /// Liegt ein Lager nach viel Schnee, oder wenn viel Schnee kommt, in einer Lawinenbahn oder unter brüchigem Eis und ist ihnen das zu gefährlich, gehen sie in das nächste sichere Lager hinunter, aber nur, wenn der Weg dorthin weniger gefährlich ist als die Nacht.
    /// Umgekehrt wartet im Lager, wer nur zum Ausruhen hinunter wollte, solange der Weg gefährlicher ist als das Bleiben und ihm zu gefährlich.
    /// </summary>
    private void BleibenOderHinunter(Dictionary<int, Tagesauftrag> r)
    {
        _gehalten.Clear();
        // In ein Lager, das nach der Vorhersage bald in der Bahn liegt, geht heute keiner zum Schlafen hinauf
        foreach (var gr in r.Values.Where(a => a.Nach > a.Von && a.Nach <= Letztes && Lager[a.Nach].Steht && Schlaeft(a) == a.Nach && !Von(a.Wer).M.Spieler).GroupBy(a => (a.Von, a.Nach)).ToArray())
        {
            var kopf = WerSagtEs(gr.Key.Von); var p = Jetzt(kopf); p.Energie = 80; if (ZuViel(kopf, p, ImZelt(p, gr.Key.Nach, ErwarteterSchnee(kopf, gr.Key.Nach)), gr.Key.Nach)) foreach (var a in gr) { r[a.Wer] = new(a.Wer, Tagwerk.Ruhen, a.Von, a.Von); if (kopf == Chef) _gehalten.Add((a.Wer, gr.Key.Nach)); }
        }
        // Auch wenn alle Lager stehen, trägt, prüft und steigt heute keiner dort, wo es dem, der das Sagen hat, zu gefährlich ist, etwa im Orkan am Grat. Um den neuen Weg und das Gipfelteam kümmern sich ZuGefaehrlich und WegZuGefaehrlich
        foreach (var gr in r.Values.Where(a => a.Nach > a.Von && a.Nach <= Letztes && a.Was is (Tagwerk.LastenTragen or Tagwerk.ZumLager or Tagwerk.Runde or Tagwerk.SeilePruefen) && !Von(a.Wer).M.Spieler && Angriff?.Leute.Contains(a.Wer) != true).GroupBy(a => (a.Von, a.Nach)).ToArray())
            if (!TrautSich(WerSagtEs(gr.Key.Von), gr.Key.Von, gr.Key.Nach)) foreach (var a in gr) r[a.Wer] = new(a.Wer, Tagwerk.Ruhen, a.Von, a.Von);
        foreach (var hier in r.Values.Where(a => Von(a.Wer) is { Da: true, Wo: > 0, Erkundet: null }).GroupBy(a => Von(a.Wer).Wo).ToArray())
        {
            int wo = hier.Key; var kopf = WerSagtEs(wo); var p = Jetzt(kopf); p.Energie = 80; double schnee = ErwarteterSchnee(kopf, wo), bleiben = ImZelt(p, wo, schnee);
            if (bleiben > 0 && ZuViel(kopf, p, bleiben, wo) && Sicherer(p, wo, bleiben, schnee) is { } ziel)
                foreach (var a in hier) { if (a.Was != Tagwerk.Gipfelgang && Schlaeft(a) == wo && Von(a.Wer).M.Koerper.Gehen.Kann != Kann.GehtNicht) { r[a.Wer] = new(a.Wer, Tagwerk.Hinunter, wo, ziel, 9200 + 50 * wo + ziel); if (kopf == Chef) _gehalten.Add((a.Wer, wo)); } }
            else foreach (var gr in hier.Where(a => a.Was == Tagwerk.Hinunter && a.Nach < wo).GroupBy(a => (a.Gruppe, a.Nach)))
            {
                if (gr.Any(a => DraengtHinunter(Von(a.Wer)))) continue; double weg = AufDemAbstieg(p, wo, gr.Key.Nach);
                if (weg > bleiben && ZuViel(kopf, p, weg, wo - 1)) foreach (var a in gr) r[a.Wer] = new(a.Wer, Tagwerk.Ruhen, wo, wo);
            }
        }
    }
    /// <summary>Wen der Leiter im Vorschlag aus welchem Lager heraushält, und was davon für den laufenden Tag gilt. Der Tag hält es fest, ein späterer Blick auf den Vorschlag ändert daran nichts.</summary>
    private readonly List<(int Wer, int Lager)> _gehalten = new(); private (int Wer, int Lager)[] _gehaltenHeute = Array.Empty<(int, int)>();
    /// <summary>Eine Lawine oder Eis hat ein Lager mitgenommen, aus dem der Leiter sie herausgehalten hat: Er hat ein Unglück verhindert. Wer nur dabei war, dankt es ihm weniger.</summary>
    private void Verhindert(IReadOnlyCollection<int> weg)
    {
        if (_bez is null) return;
        foreach (int z in weg)
        {
            var gerettet = _gehaltenHeute.Where(g => g.Lager == z).Select(g => Von(g.Wer)).Where(x => x.Da && x.Wo != z && x.Nummer != Leiter).Distinct().ToArray(); if (gerettet.Length == 0) continue;
            foreach (var x in gerettet) Folge(x.Nummer, Leiter, Folgeart.UnglueckVerhindert);
            foreach (var x in Da.Where(x => x.Nummer != Leiter && !gerettet.Contains(x))) Folge(x.Nummer, Leiter, Folgeart.UnglueckVerhindert, _bez.R.DabeiMal);
            var wen = gerettet.FirstOrDefault(x => x.M.Spieler) ?? gerettet[0]; Melde("berg.unglueck_verhindert", 20, z, new[] { Leiter, wen.Nummer }, new[] { Ort(z) });
        }
    }
    /// <summary>Das nächste Lager darunter, in dem sie mit dem Weg dorthin sicherer sind als hier. null, wenn es keines gibt.</summary>
    private int? Sicherer(Person p, int wo, double bleiben, double schnee)
    {
        for (int z = wo - 1; z >= 0; z--) if ((z == 0 || Lager[z].Steht) && 1 - (1 - AufDemAbstieg(p, wo, z)) * (1 - ImZelt(p, z, schnee)) < bleiben) return z; return null;
    }
}
