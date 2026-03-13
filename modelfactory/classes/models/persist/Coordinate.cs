namespace modelfactory.classes.models.persist;

public class Coordinate
{
    public int CoordinateId { get; set; }
    public int EPSG { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}