/// <summary>
/// 各ジャンルごとに、これを継承させてPlatformTypeのみ設定したSingletonMonoBehaviourBaseを作る
/// </summary>
public abstract class SingletonClassBase : ISingleton
{
    public SingletonClassBase()
    {
        Init();
    }

    public void Init()
    {
        SingletonManager.Instance.RegisterSingleton(this);
        OnInit();
    }
    public void ResetInstance()
    {
        OnReset();
    }
    public void Release()
    {
        OnRelease();
    }

    /// <summary> 初期化時 </summary>
    protected virtual void OnInit() { }

    /// <summary> タイトルバックなどの、解放されない初期化 </summary>
    protected virtual void OnReset() { }

    /// <summary> 解放時 </summary>
    protected virtual void OnRelease() { }
}

/// <summary>
/// 型ごとの <c>Instance</c> アクセサを提供するシングルトンの共通基底クラス。
/// </summary>
public abstract class SingletonClassBase<TSelf> : SingletonClassBase where TSelf : class, ISingleton
{
    public static TSelf Instance => SingletonManager.Get<TSelf>();
}
