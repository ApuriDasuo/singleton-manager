using UnityEngine;

/// <summary>
/// 各ジャンルごとに、これを継承させてPlatformTypeのみ設定したSingletonMonoBehaviourBaseを作る
/// </summary>
public abstract class SingletonMonoBehaviourBase : MonoBehaviour, ISingleton
{
    public void Init()
    {
        OnInit();
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
        SingletonManager.Instance.RegisterSingleton(this);
    }

    public void Release()
    {
        OnRelease();
        Destroy(gameObject);
    }

    public void ResetInstance()
    {
        OnReset();
    }

    /// <summary> 初期化時 </summary>
    protected virtual void OnInit() { }

    /// <summary> タイトルバックなどの、解放されない初期化 </summary>
    protected virtual void OnReset() { }

    /// <summary> 解放時 </summary>
    protected virtual void OnRelease() { }
}

/// <summary>
/// 型ごとの <c>Instance</c> アクセサを提供するMonoBehaviourベースのシングルトン。
/// </summary>
public abstract class SingletonMonoBehaviourBase<TSelf> : SingletonMonoBehaviourBase where TSelf : class, ISingleton
{
    public static TSelf Instance => SingletonManager.Get<TSelf>();
}
