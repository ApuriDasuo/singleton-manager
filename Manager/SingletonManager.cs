using System;
using System.Collections.Generic;
using UnityEngine;

public class SingletonManager
{
    private static readonly Lazy<SingletonManager> _lazyInstance =
        new Lazy<SingletonManager>(() =>
        {
            var manager = new SingletonManager();
            manager.Init();
            return manager;
        });

    public static SingletonManager Instance => _lazyInstance.Value;

    private List<ISingleton> _singletonPlatformList;
    private Dictionary<Type, ISingleton> _singletonTypeDictionary;

    public static T Get<T>() where T : class, ISingleton
    {
        return Instance.GetInstance<T>();
    }

    private void Init()
    {
        _singletonPlatformList = new List<ISingleton>();
        _singletonTypeDictionary = new Dictionary<Type, ISingleton>();
    }

    public void Release()
    {
        // UnregisterSingleton内でリストの中身を削除するため、配列にコピーしてからループする
        var singletonArray = _singletonPlatformList.ToArray();
        foreach (var singleton in singletonArray)
        {
            UnregisterSingleton(singleton);
        }
    }

    public void ResetInstance()
    {
        foreach (var singleton in _singletonPlatformList)
        {
            singleton.ResetInstance();
        }
    }

    public void RegisterSingleton(ISingleton singleton)
    {
        var singletonType = singleton.GetType();
        if (_singletonTypeDictionary.ContainsKey(singletonType))
        {
            Debug.LogError($"Register失敗。すでに登録済み => Type：{singletonType.Name}");
            return;
        }

        _singletonPlatformList.Add(singleton);
        _singletonTypeDictionary[singletonType] = singleton;
    }

    public void UnregisterSingleton(ISingleton singleton)
    {
        var singletonType = singleton.GetType();

        if (!_singletonTypeDictionary.ContainsKey(singletonType))
        {
            Debug.LogWarning($"Unregister 失敗。未登録のSingleton => Type：{singletonType.Name}");
            return;
        }

        _singletonPlatformList.Remove(singleton);
        _singletonTypeDictionary.Remove(singletonType);
        singleton.Release();
    }

    /// <summary>
    /// シングルトンを取得
    /// ※明示的にNull判定を行っているので、Monobihaviorでも「?」null条件演算子を使用可能
    /// </summary>
    private T GetInstance<T>() where T : class, ISingleton
    {
        if (!_singletonTypeDictionary.TryGetValue(typeof(T), out var singleton))
        {
            Debug.LogError($"GetInstance失敗。未登録のSingleton => Type：{typeof(T).Name}");
            return null;
        }

        if (singleton == null)
        {
            Debug.LogError($"GetInstance失敗。登録済singletonがNull => Type：{typeof(T).Name}");
            return null;
        }
        return singleton as T;
    }
}
