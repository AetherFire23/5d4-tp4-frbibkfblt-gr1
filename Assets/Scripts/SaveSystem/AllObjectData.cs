using System.Collections.Generic;

namespace SaveSystem
{
    /// <summary>
    /// Serializable object that contains a list of object data because C# can't serialize a list directly 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [System.Serializable]
    public class AllObjectData<T> where T : ObjectData
    {
        public List<T> objectDatas;

        public void SetObjectDatas(List<T> objectDatas)
        {
            this.objectDatas = objectDatas;
        }
    }

    public class AllObjectData : AllObjectData<ObjectData>
    {
        
    }
}