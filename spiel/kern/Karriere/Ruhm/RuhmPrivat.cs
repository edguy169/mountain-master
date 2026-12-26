using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Was aus dem Leben der Leute in die Zeitung und in die Post kommt: Hochzeit, Kinder, wen ein Toter zurücklässt und Tricks, die herauskommen (P194, P196, P239)
public sealed partial class Ruhmthema
{
    /// <summary>Wen jemand zurücklässt. Bis sein Team zurück ist und es in der Zeitung steht, hat ihn das Thema Beziehungen schon vergessen.</summary>
    private readonly SortedDictionary<int, string> _hinterlaesst = new();

    private void VerbindePrivat()
    {
        // Am Berg steht es erst in der Zeitung, wenn sein Team zurück ist
        Auf<Gestorben>(m => { if (K.Spieler != 0 && (m.Art is not (Todesart.AmBerg or Todesart.Verschollen) || K.Fahrten.Laufende(m.Wer) is not null) && Familie(m.Wer) is { Length: > 0 } f) _hinterlaesst[m.Wer] = f; });
        // Beide melden sich, in der Zeitung steht es einmal
        Auf<Geheiratet>(m => { if (m.Partner > 0 && m.Partner < m.Wer) return; var beide = m.Partner > 0 ? new[] { m.Wer, m.Partner } : new[] { m.Wer }; Melden(Newsart.Privat, m.Partner > 0 ? Ruhmtexte.Von("karriere_ruhm.news_hochzeit", ("wer", NameVon(m.Wer)), ("partner", NameVon(m.Partner))) : Ruhmtexte.Von("karriere_ruhm.news_hochzeit_ohne_namen", ("wer", NameVon(m.Wer))), "", beide, beide.Max(AnsehenOderEhrung), true); FreundSchreibt(beide, "karriere_ruhm.post_hochzeit"); });
        Auf<KindGeboren>(m => { if (m.Zweiter || !K.Bestand.Lebt(m.Elternteil)) return; int p = K.Beziehungen.PartnerNummer(m.Elternteil); var eltern = p > 0 ? new[] { m.Elternteil, p } : new[] { m.Elternteil }; Melden(Newsart.Privat, Ruhmtexte.Von("karriere_ruhm.news_kind_geboren", ("wer", Namen(eltern))), "", eltern, eltern.Max(AnsehenOderEhrung), true); FreundSchreibt(eltern, "karriere_ruhm.post_kind"); });
        Auf<TrickAufgeflogen>(m =>
        {
            string art = m.Was switch { Trick.PlanVerheimlichen => "karriere_ruhm.news_trick_plan", Trick.FalschesErzaehlen => "karriere_ruhm.news_trick_falsch", Trick.OpferBeschuldigen => "karriere_ruhm.news_trick_opfer", _ => "karriere_ruhm.news_trick_absprache" }; var beide = new[] { m.Wer, m.Gegen };
            Melden(Newsart.Streit, Ruhmtexte.Von(art, ("wer", NameVon(m.Wer)), ("gegen", NameVon(m.Gegen))), "", beide, beide.Max(AnsehenOderEhrung), true);
            if (m.Gegen == K.Spieler && K.SpielerLebt) Schicke(Postart.Streit, Postweg.Brief, Bote(m.Wer), m.Wer, "", Ruhmtexte.Von("karriere_ruhm.post_trick", ("wer", NameVon(m.Wer))), (int)Wuerfel.RandInt(3, 15));
        });
    }

    /// <summary>Von engen Freunden erfährt der Spieler es selbst, von allen anderen nur aus der Zeitung.</summary>
    private void FreundSchreibt(int[] wer, string text)
    {
        if (!K.SpielerLebt || wer.Contains(K.Spieler) || wer.Where(w => K.Beziehungen.Kennt(K.Spieler, w) && Nah(w) >= _eng).OrderByDescending(Nah).ThenBy(w => w).FirstOrDefault() is not (> 0 and var freund)) return;
        Schicke(Postart.Privat, Postweg.Brief, freund, freund, "", Ruhmtexte.Von(text), (int)Wuerfel.RandInt(5, 20));
    }

    /// <summary>Partner und Kinder unter 18 in einem kurzen Satz, leer ohne beides (P196).</summary>
    private string Familie(int wer)
    {
        int partner = K.Beziehungen.PartnerNummer(wer), kinder = K.Beziehungen.KinderVon(wer).Count(g => g.AddYears(18) > K.Heute); string name = partner > 0 && K.Bestand.Lebt(partner) ? NameVon(partner) : "";
        var t = (name.Length > 0, kinder) switch
        {
            (true, 0) => Ruhmtexte.Von("karriere_ruhm.nachruf_partner", ("partner", name)), (true, 1) => Ruhmtexte.Von("karriere_ruhm.nachruf_partner_kind", ("partner", name)), (true, _) => Ruhmtexte.Von("karriere_ruhm.nachruf_partner_kinder", ("partner", name), ("kinder", kinder)),
            (false, 1) => Ruhmtexte.Von("karriere_ruhm.nachruf_kind"), (false, > 1) => Ruhmtexte.Von("karriere_ruhm.nachruf_kinder", ("kinder", kinder)), _ => partner == 0 && K.Beziehungen.Stand(wer) == Familienstand.Verheiratet ? Ruhmtexte.Von("karriere_ruhm.nachruf_zuhause") : null,
        };
        return t is null ? "" : Ruhmtexte.Verpackt(t);
    }
    private string Hinterlaesst(int wer) => _hinterlaesst.Remove(wer, out var t) ? t : "";

    private void SchreibePrivat(JsonObject teil) { if (_hinterlaesst.Count > 0) teil["familie"] = new JsonArray(_hinterlaesst.SelectMany(h => new JsonNode?[] { h.Key, h.Value }).ToArray()); }
    private void LiesPrivat(JsonObject teil) { if (teil["familie"] is JsonArray l) for (int i = 0; i < l.Count; i += 2) _hinterlaesst[l[i]!.GetValue<int>()] = l[i + 1]!.GetValue<string>(); }
}
