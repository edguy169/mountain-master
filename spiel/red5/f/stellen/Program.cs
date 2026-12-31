using Red5F;
var kern = args[1];
switch (args[0])
{
    case "felder": Felder.Lauf(Quelle.Lade(kern), args[2]); return 0;
    case "vergleiche": Vergleiche.Lauf(Quelle.Lade(kern), args[2]); return 0;
    case "vorgaben": Vorgaben.Lauf(Quelle.Lade(kern), args[2]); return 0;
    default: return 2;
}
