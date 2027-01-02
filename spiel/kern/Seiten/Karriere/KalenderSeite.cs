using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Alles, was ansteht, in einer Liste (Anfrage 108): Fahrten, Fristen, offene Fragen, Termine und Verträge. Der Kalender und die Leiste der nächsten Dinge lesen dasselbe.</summary>
internal static class Anstehendes
{
    /// <param name="Art">fest, offen oder frist, so wie im Kalender gefärbt wird.</param>
    public sealed record Ding(DateOnly Tag, DateOnly Bis, string Art, string Was, Fahrt? Fahrt = null, Fristart? Frist = null, Karrierefrage? Frage = null, TextRef? Text = null, string Name = "");
    public static IReadOnlyList<Ding> Alle(Karrierewelt k)
    {
        int ich = k.Spieler; var l = new List<Ding>();
        foreach (var f in k.Fahrten.Von(ich)) { l.Add(new(f.Abreise, f.Rueckkehr, "fest", "fahrt", f)); if (f.Stand == Fahrtstand.Geplant) foreach (var x in k.Expeditionen.Fristen(f.Nr).Where(x => !x.Erledigt && x.Art is not (Fristart.Abreise or Fristart.Anmarsch) && x.Bis >= k.Heute)) l.Add(new(x.Bis, x.Bis, "frist", "frist", f, x.Art)); }
        foreach (var q in k.Fragen.Offen) l.Add(new(q.Bis, q.Bis, "offen", "frage", Frage: q)); foreach (var t in k.Kalender.Termine) l.Add(new(t.Tag, t.Tag, "fest", "termin", Text: t.Text));
        foreach (var v in k.Geld.Vertraege(ich)) if (v.Bis is { } bis) l.Add(new(bis, bis, "frist", "vertrag", Name: v.Name)); foreach (var v in k.Geld.Medienvertraege(ich)) l.Add(new(v.Frist, v.Frist, "frist", "buch", k.Fahrten.Finde(v.FahrtNr)));
        return l.OrderBy(x => x.Tag).ThenBy(x => x.Was, StringComparer.Ordinal).ToArray();
    }
}

/// <summary>Der Kalender: das Jahr auf einen Blick und daneben, was kommt (oberflaeche/calendar.png, P77, P92, P244).</summary>
public sealed class KalenderSeite : Lebensseite
{
    private int _jahr;
    protected override void VonVorn() { base.VonVorn(); _jahr = 0; }
    internal KalenderSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Kalender, "Calendar, das Jahr und was ansteht (Anfrage 108)",
        new Angabe("monate", Typ.Liste, "zwölf Monate, je name, vorbei, leer (Tage vor dem Ersten ab Montag) und tage (je tag, datum, klick (ob man ihn frei nehmen oder zurückgeben kann), art (heute, fest, offen, frist, urlaub oder leer), vorbei und titel)"), new Angabe("kuerzel", Typ.Liste, "Montag bis Sonntag, ein Buchstabe"), new Angabe("legende", Typ.Liste, "je art und name"))
    {
        Entscheidung("urlaubstag", "Einen Tag im Kalender anklicken: frei nehmen oder doch arbeiten (P79, Antwort werte)", d => { if (!Vorbei && DateOnly.TryParseExact(Text(d, "datum"), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var t)) K.Verteiler.Schritt(() => Urlaubsklick(t)); return null; }, new Angabe("datum", Typ.Text, "Jahr-Monat-Tag"));
    }
    private int Jahr => _jahr == 0 ? K.Heute.Year : _jahr;
    protected override string Titel => T("karriere_kalender.titel");
    protected override IEnumerable<Knopf> Reiter => !K.SpielerLebt ? Array.Empty<Knopf>() : Enumerable.Range(K.Heute.Year, 3).Select(j => Zeigt("jahr" + j, j.ToString(System.Globalization.CultureInfo.InvariantCulture), () => _jahr = j, j == Jahr));

    private string Text(Anstehendes.Ding d) => d.Was switch
    {
        "fahrt" => Bergname(d.Fahrt!.Ziel), "frist" => T("karriere_kalender.frist", ("was", T("karriere_fahrt.frist_" + d.Frist!.Value.ToString().ToLowerInvariant())), ("berg", Bergname(d.Fahrt!.Ziel))), "frage" => d.Frage!.Von > 0 && NameVon(d.Frage.Von) is { Length: > 0 } n ? T("karriere_kalender.antwort", ("name", n)) : T("karriere_kalender.entscheiden"),
        "termin" => Satz(d.Text!), "vertrag" => T("karriere_kalender.vertrag", ("name", d.Name)), _ => T("karriere_kalender.buch", ("berg", d.Fahrt is { } f ? Bergname(f.Ziel) : "")),
    };

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) { yield return Ende; yield break; }
        var z = new List<Blattzeile>(); int i = 0;
        z.Add(new(T("karriere_kalender.urlaub_uebrig"), Tage(K.Geld.Urlaubsrest(Ich, K.Heute.Year))) { Unten = T("karriere_kalender.anklicken") });
        if (Urlaubsfrage != default && Urlaubsfrage >= K.Heute) z.Add(new(T("karriere_kalender.nochmal", ("tag", F.TagMonat(Urlaubsfrage))), "", "achtung") { Unten = Urlaubsfolge(Urlaubsfrage) });
        foreach (var d in Anstehendes.Alle(K).Where(d => d.Bis >= K.Heute && d.Tag.Year <= Jahr))
        {
            int nr = d.Fahrt?.Nr ?? 0; var k = d.Was switch { "frage" => new[] { ZurFrage(d.Frage!) }, "fahrt" or "frist" => new[] { Zu("fahrt" + nr + "_" + i, T("karriere_zuhause.ansehen"), Karriereseitennamen.Fahrt, () => A.Fahrt = nr) }, "buch" => new[] { Zu("buch" + i, T("karriere_zuhause.ansehen"), Karriereseitennamen.Buecher) }, "vertrag" => new[] { Zu("vertrag" + i, T("karriere_zuhause.ansehen"), Karriereseitennamen.Arbeit) }, _ => Array.Empty<Knopf>() }; i++;
            z.Add(new Blattzeile(Text(d), "", "", k) { Vorn = d.Tag.Year == K.Heute.Year ? F.TagMonat(d.Tag) : F.TagMonatJahr(d.Tag), Unten = d.Was == "fahrt" ? T("karriere_kalender.bis", ("tag", F.TagMonat(d.Bis))) : d.Was == "frage" ? Kern.Texte.Hole(d.Frage!.Text) is { Length: > 90 } s ? s[..s.LastIndexOf(' ', 88)] + " …" : Kern.Texte.Hole(d.Frage.Text) : "" });
        }
        yield return new Block("kommt", T("karriere_kalender.kommt"), "rechts", true, z, Zu("eintragen", T("karriere_woche.einzeln"), Karriereseitennamen.Woche));
    }

    protected override void Mehr(JsonObject o)
    {
        var dinge = K.SpielerLebt ? Anstehendes.Alle(K) : Array.Empty<Anstehendes.Ding>(); o["kuerzel"] = Texte(Enumerable.Range(0, 7).Select(i => F.Wochentag(new DateOnly(1963, 1, 7).AddDays(i))[..1])); o["legende"] = Liste(new[] { "fest", "offen", "frist", "urlaub" }.Select(a => new JsonObject { ["art"] = a, ["name"] = T("karriere_kalender.art_" + a) }));
        o["monate"] = Liste(Enumerable.Range(1, K.SpielerLebt ? 12 : 0).Select(m =>
        {
            var erster = new DateOnly(Jahr, m, 1); return new JsonObject
            {
                ["name"] = F.Monat(m), ["vorbei"] = erster.AddMonths(1) <= K.Heute, ["leer"] = ((int)erster.DayOfWeek + 6) % 7, ["tage"] = Liste(Enumerable.Range(0, DateTime.DaysInMonth(Jahr, m)).Select(t =>
                {
                    var tag = erster.AddDays(t); var da = dinge.Where(d => d.Tag <= tag && tag <= d.Bis).ToArray(); var d = da.FirstOrDefault(x => x.Art == "offen") ?? da.FirstOrDefault(x => x.Art == "frist") ?? da.FirstOrDefault(); bool frei = tag >= K.Heute && K.Geld.FreierTag(Ich, tag); return new JsonObject { ["tag"] = t + 1, ["datum"] = tag.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), ["klick"] = Urlaubstag(tag), ["art"] = frei ? "urlaub" : tag == K.Heute ? "heute" : d?.Art ?? "", ["vorbei"] = tag < K.Heute, ["titel"] = da.Length == 0 ? "" : string.Join(", ", da.Select(Text)) };
                })),
            };
        }));
    }
}
