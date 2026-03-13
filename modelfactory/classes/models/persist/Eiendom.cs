namespace modelfactory.classes.models.persist;

public class Eiendom
{
    public int Knr {get; set;}
    public int Gnr {get; set;}
    public int Bnr {get; set;}
    public int Snr {get; set;}
    public int Fnr {get; set;}
    public int? Andelsnummer {get; set;}
    public int Bygningsnummer  {get; set;}
    public string GateAdresse {get; set;}
    
    public string Attestnummer {get; set;}
    public int CoordinateId {get; set;}
}