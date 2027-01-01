namespace MountainMaster.Kern.Karriere.Platzhalter;

/// <summary>Platzhalter für Thema 8. Es gibt noch keine Seiten, die eigene Figur entscheidet selbst.</summary>
public class SeitenPlatzhalter : Thema, ISeiten
{
    public override string Kennung => "seiten";
    public virtual bool FragtSpieler => false;
    public virtual bool SpieltAmBerg => false;
    public virtual bool BringtHeim(Fahrt f) => false;
}
