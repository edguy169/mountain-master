using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests;

int Zahl(string n, int d) { int i = Array.IndexOf(args, "--" + n); return i >= 0 ? int.Parse(args[i + 1]) : d; }
Ort.Wurzel(".");


        int ab = Zahl("ab", 1), zahl = Zahl("zahl", 30), laeufe = 0, mit = 0, zuHoch = 0, zuTief = 0;
        for (int nr = ab; nr < ab + zahl; nr++)
        {
            var r = new Random(nr * 31 + 5);
            using var k = Red5.Summen.Kern(nr, r, out string was); if (was is null) continue; laeufe++;
            var x = k.Expedition; var z = k.Gelaende!.Z; double war = x.Lager[0].Hoehe; int tage = 0; bool h = false, t_ = false;
            void Merke() { foreach (var l in x.Leute) war = Math.Max(war, x.Lager[Math.Min(l.Wo, x.Letztes)].Hoehe); if (k.Bergtour is { } t) foreach (var g in t.Gruppen) war = Math.Max(war, z[g.Feld]); }
            while (x.Stand == MountainMaster.Kern.Leiten.Expeditionsstand.Laeuft && tage++ < Zahl("tage", 60))
            {
                if (x.LagerFrage is { } f) x.Waehle(f.Lager, f.Wege[0]);
                var plan = x.Vorschlag().ToList();
                if (k.BeginneEtappe(plan) is { } t) { t.Spielweise = Spielweise.Ueberspringen; int n = 0; while (!k.Bergtour.Fertig && n++ < 20000) { t = k.Bergtour; if (t.Frage is { } q) t.Antworte(q.Rat.Nr); else if (t.Notfrage is { } nq) t.AntworteNotfall(nq.Rat); else t.Schritt(); Merke(); } }
                k.RechneTag(plan); if (k.Expedition is null) break; Merke();
                if (x.Gipfel.Count > 0) break;
                double zeigt = x.Lager[Math.Clamp(x.NaechstesLager - 1, 0, x.Letztes)].Hoehe;
                if (zeigt > war + 100 && !h) { h = true; Console.WriteLine($"  Saat {nr} {was} Tag {x.TagNr}: Anzeige {zeigt:0} m, hoechstens jemand auf {war:0} m"); }
                if (zeigt < war - 100) t_ = true;
            }
            if (h) zuHoch++; if (t_) zuTief++;
        }
        Console.WriteLine($"{laeufe} Expeditionen: Anzeige hoeher als je jemand war in {zuHoch}, niedriger in {zuTief}");
        