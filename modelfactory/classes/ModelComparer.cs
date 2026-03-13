namespace modelfactory.classes;

public class ModelComparer
{
    /// <summary>
    /// Looks at two lists of models and compares properties. Creates new list of models.
    /// </summary>
    /// <param name="listOne">List for comparison</param>
    /// <param name="listTwo">List for comparison</param>
    /// <typeparam name="T">Result type parameter</typeparam>
    /// <typeparam name="TB">Comparison type parameter</typeparam>
    /// <typeparam name="TC">Comparison type parameter</typeparam>
    /// <returns>New list of type T</returns>
    public static List<T> CompareAndCreate<T,TB,TC>(List<TB> listOne,List<TC> listTwo)
    {
        //For-loop for hvilke egenskaper(properties) som skal sjekkes opp mot hverandre?
        //Iterer etter hvor mange egenskaper som skal sjekkes.
        /*for (int i = 0; i < someArrayOfStrings; i++)
        {
            
        }*/
        List<T> someList = new(); 
        return someList;
    }
}