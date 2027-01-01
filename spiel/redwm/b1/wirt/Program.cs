// Wirt für Prüfer 1: dieselbe Brücke wie im Spiel, dazu "!stand", das den Zustand der eigenen Figur ausgibt. Am Spiel ändert er nichts.
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

string Arg(string n, string d) { int i = Array.IndexOf(args, n); return i >= 0 ? args[i + 1] : d; }
using var kern = new Spielkern(Arg("--repo", "."), long.Parse(Arg("--saat", "1")), null, Arg("--einstellungen", "/tmp/b1"));
kern.Starte("massiv_09_yosemite");
kern.Bruecke.AnOberflaeche += t => Console.Out.WriteLine(t);
string? z;
while ((z = Console.In.ReadLine()) is not null)
{
    if (z == "!stand") Console.Out.WriteLine(new JsonObject { ["b1stand"] = Stand() }.ToJsonString());
    else kern.Bruecke.VonOberflaeche(z);
    Console.Out.Flush();
}

JsonObject Stand()
{
    var o = new JsonObject();
    var k = kern.Karrierewelt; if (k is null) return o;
    int ich = k.Spieler;
    string N(int w) => w == 0 ? "" : k.Bestand.Finde(w)?.Name ?? "#" + w;
    JsonArray A(IEnumerable<string> s) => new(s.Select(x => (JsonNode?)x).ToArray());
    void Wert(string n, Func<JsonNode?> f) { try { o[n] = f(); } catch (Exception e) { o[n] = "?" + e.GetType().Name + " " + e.Message; } }
    Wert("heute", () => k.Heute.ToString("yyyy-MM-dd"));
    Wert("ich", () => ich); Wert("name", () => N(ich)); Wert("lebt", () => k.SpielerLebt); Wert("alter", () => ich == 0 ? 0 : k.Bestand.Alter(ich));
    if (ich == 0) return o;
    Wert("lage", () => k.Lage.ToString());
    Wert("stand", () => k.Ruhm.Stand(ich).ToString());
    Wert("konto", () => k.Geld.Konto(ich));
    Wert("beruf", () => k.Geld.Beruf(ich));
    Wert("lohn", () => k.Geld.Lohn(ich));
    Wert("wohnung", () => { var h = k.Geld.Haushalt(ich); return $"{h.Wohnung} eigen={h.Eigen} art={h.Lebensart} auto={h.Fahrzeug}"; });
    Wert("schulden", () => { var h = k.Geld.Haushalt(ich); return $"kreditrest={h.Kreditrest} raten={h.Raten} schulden={h.Schulden}"; });
    Wert("wohnt", () => k.Leute.Wohnorte.Count > ich ? null : null);
    Wert("land", () => k.Leute.Wohnland(ich));
    Wert("partner", () => $"{k.Beziehungen.Stand(ich)} {N(k.Beziehungen.PartnerNummer(ich))}");
    Wert("kinder", () => k.Beziehungen.Kinder(ich));
    Wert("mentor", () => N(k.Beziehungen.Mentor(ich) ?? 0));
    Wert("schuetzlinge", () => A(k.Beziehungen.Schuetzlinge(ich).Select(N)));
    Wert("freunde", () => A(k.Beziehungen.Freunde(ich).Select(N).OrderBy(x => x)));
    Wert("verein", () => k.Expeditionen.Verein(ich));
    Wert("krank_bis", () => k.Leute.KrankBis(ich)?.ToString("yyyy-MM-dd") ?? "");
    Wert("kann_klettern", () => k.Leute.KannKlettern(ich));
    Wert("dauerschaden", () => A(k.Leute.Dauerschaeden(ich).Select(d => d.ToString()!)));
    Wert("ausruestung", () => A(k.Geld.Ausruestung(ich).Select(a => $"{a.Teil}:{a.Modell}:{a.Zustand}").OrderBy(x => x)));
    Wert("eingelagert", () => A(k.Expeditionen.Eingelagertes(ich).Select(x => x.ToString()!)));
    Wert("fahrten", () => A(k.Fahrten.Alle.Where(f => f.Leute.Contains(ich)).Select(f => $"{f.Nr} {f.Art} {f.Ziel.Replace("OBJ_", "")} {f.Route.Replace("ROUTE_", "")} {f.Stand} ab={f.Abreise:yyyy-MM-dd} zurueck={f.Rueckkehr:yyyy-MM-dd} leiter={N(f.Leiter)} mit=[{string.Join(", ", f.Leute.Where(x => x != ich).Select(N))}] stil={f.Stil} von={f.Von}")));
    Wert("traum", () => k.Planung.Lebenstraum(ich)?.ToString() ?? "");
    Wert("ziele", () => A(k.Planung.Ziele(ich).Select(x => x.ToString()!)));
    Wert("fragen", () => A(k.Fragen.Offen.Select(q => $"{q.Nr} {q.Art} [{string.Join(" | ", q.Antworten.Select(a => a.Schluessel))}] ohne={q.OhneAntwort} vorschlag={q.Vorschlag} bis={q.Bis:yyyy-MM-dd}")));
    Wert("buchungen", () => A(k.Geld.Buchungen(ich).TakeLast(12).Select(b => $"{b.Tag:yyyy-MM-dd} {b.Was} {b.Betrag}")));
    Wert("touren", () => k.Ruhm.TourenVon(ich).Count);
    Wert("letzte_tour", () => k.Ruhm.TourenVon(ich).LastOrDefault()?.ToString() ?? "");
    Wert("woche", () => A(Enum.GetValues<DayOfWeek>().Select(d => { var t = k.Kalender.Am(k.Heute.AddDays((d - k.Heute.DayOfWeek + 7) % 7)); return $"{d}:{t.Erste}"; })));
    return o;
}
