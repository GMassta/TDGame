using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Unity.Entities;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public static class AddressableLoader
{
    private static Dictionary<string, AsyncOperationHandle> _progress = new ();
    
    public static bool LoadAddressable<T>(string key, out T result)
    {
        result = default;
        
        if (_progress.TryGetValue(key, out var handler))
        {
            if (handler.Status == AsyncOperationStatus.Succeeded)
            {
                result = (T)handler.Result;
                _progress.Remove(key);
                return true;
            }

            return false;
        }
        
        var operationHandle = Addressables.LoadAssetAsync<T>(key);
        _progress[key] = operationHandle;
        return false;
    }
}