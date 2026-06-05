using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;


public static class PrefabLoader 
{

    public static void Load(string prefabName, System.Action<GameObject> callback)
    {
        Addressables.LoadAssetAsync<GameObject>(prefabName)
       .Completed += (AsyncOperationHandle<GameObject> obj) =>
       { 
           callback(obj.Result); 
       };
    }
}
