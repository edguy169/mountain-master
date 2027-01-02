using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>Der Artikel vor einem Berg, in beiden Sprachen.</summary>
public static class BergartikelTests
{
    [Pruefung]
    public static void Artikel_wo_der_Berg_einen_hat()
    {
        foreach (var (name, en, an, zu, den, der) in new[]
        {
            ("Eiger", "the Eiger", "am Eiger", "zum Eiger", "den Eiger", "der Eiger"), ("Jungfrau", "the Jungfrau", "an der Jungfrau", "zur Jungfrau", "die Jungfrau", "die Jungfrau"), ("Matterhorn", "the Matterhorn", "am Matterhorn", "zum Matterhorn", "das Matterhorn", "das Matterhorn"),
            ("Mount Everest", "Mount Everest", "am Mount Everest", "zum Mount Everest", "den Mount Everest", "der Mount Everest"), ("K2", "K2", "am K2", "zum K2", "den K2", "der K2"), ("Annapurna I", "Annapurna I", "an der Annapurna I", "zur Annapurna I", "die Annapurna I", "die Annapurna I"),
            ("Grandes Jorasses", "the Grandes Jorasses", "an den Grandes Jorasses", "zu den Grandes Jorasses", "die Grandes Jorasses", "die Grandes Jorasses"), ("Großer Priel", "the Großer Priel", "am Großen Priel", "zum Großen Priel", "den Großen Priel", "der Große Priel"), ("Kleine Halt", "the Kleine Halt", "an der Kleinen Halt", "zur Kleinen Halt", "die Kleine Halt", "die Kleine Halt"),
            ("La Meije", "La Meije", "an La Meije", "zu La Meije", "La Meije", "La Meije"), ("Sahara Desert Traverse", "Sahara Desert Traverse", "an Sahara Desert Traverse", "zu Sahara Desert Traverse", "Sahara Desert Traverse", "Sahara Desert Traverse"), ("Dufourspitze (Monte Rosa)", "the Dufourspitze (Monte Rosa)", "an der Dufourspitze (Monte Rosa)", "zur Dufourspitze (Monte Rosa)", "die Dufourspitze (Monte Rosa)", "die Dufourspitze (Monte Rosa)"),
        }) { Ist.Gleich(en, Bergartikel.Mit(name, "the"), name); Ist.Gleich(an, Bergartikel.Mit(name, "an"), name); Ist.Gleich(zu, Bergartikel.Mit(name, "zu"), name); Ist.Gleich(den, Bergartikel.Mit(name, "den"), name); Ist.Gleich(der, Bergartikel.Mit(name, "der"), name); }
        foreach (var (name, an) in new[] { ("Grönland längs", "auf der Tour Grönland längs"), ("Amazonas zu Fuß", "auf der Tour Amazonas zu Fuß"), ("Sahara von West nach Ost", "auf der Tour Sahara von West nach Ost"), ("Südpol", "am Südpol"), ("Ténéré", "in der Ténéré"), ("Gobi", "in der Gobi") }) Ist.Gleich(an, Bergartikel.Mit(name, "an"), name);
        var t = Texte.Aus(new Dictionary<string, string> { ["a"] = "{ziel!the} is closed.", ["b"] = "You died on {ziel!the}." }, new Dictionary<string, string> { ["a"] = "Gesperrt. {ziel!der} ist zu.", ["b"] = "Gestorben {ziel!an}." }); Ist.Gleich("The Eiger is closed.", t.Hole("a", ("ziel", "Eiger")), "am Anfang groß"); Ist.Gleich("You died on Everest.", t.Hole("b", ("ziel", "Everest")), "ohne");
        t.WaehleSprache("de"); Ist.Gleich("Gesperrt. Die Jungfrau ist zu.", t.Hole("a", ("ziel", "Jungfrau")), "deutsch am Anfang"); Ist.Gleich("Gestorben am Eiger.", t.Hole("b", ("ziel", "Eiger")), "deutsch");
    }
}
