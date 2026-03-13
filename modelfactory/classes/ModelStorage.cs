using modelfactory.classes.models.persist;

namespace modelfactory.classes;

public class ModelStorage<T>
{
    public ModelStorage()
    {
        StorageList = [];
    }
    
    public List<T> StorageList { get; set; }
    
    
}