using CsvHelper.Configuration.Attributes;

namespace modelfactory.classes.models.temp;

public class matrikkelAdresse
{
    [Name("lokalid")]
    public long lokalId { init; get; }
    public string adresseTekst { init; get; }
    [Name("EPSG-kode")]
    public int EPSG { init; get; }
    [Name("Øst")]
    public double east { set; get; }
    [Name("Nord")]
    public double north { set; get; }
}