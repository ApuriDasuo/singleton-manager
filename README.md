# Singleton Manager

Unity 内で、純粋 C# シングルトンと `MonoBehaviour` ベースのシングルトンを一括管理するための軽量ライフサイクル基盤です。初期化・リセット・解放を共通化し、全シングルトンが同じ契約に従うようにします。

## フォルダ構成

```
SingletonManager/
├── Manager/   // コアインターフェイスとマネージャ実装
└── Sample/    // 使い方を示すサンプルシーンとスクリプト
```

## 中心コンセプト

- `ISingleton`: `Init()`, `ResetInstance()`, `Release()` を備えた共通インターフェイス。
- `SingletonManager`: 各シングルトン型につき 1 つのインスタンスだけを保持する遅延生成レジストリ。
- `SingletonClassBase` / `SingletonClassBase<T>`: 純粋 C# シングルトン用の基底クラス。登録処理と型付き `Instance` アクセサを提供。
- `SingletonMonoBehaviourBase` / `SingletonMonoBehaviourBase<T>`: シーンをまたいで生存させる `MonoBehaviour` シングルトン用の基底クラス。

## 使い方（C# クラス）

1. `SingletonClassBase<TSelf>` を継承します。
2. `OnInit()` / `OnReset()` / `OnRelease()` をオーバーライドしてライフサイクル処理を書きます。
3. 起動処理のどこかで 1 回だけインスタンス化し、以降は `SampleSingleton.Instance` から利用します。

```csharp
public class SampleSingleton : SingletonClassBase<SampleSingleton>
{
    public int ClickCount { get; private set; }

    protected override void OnInit()
    {
        ClickCount = 0;
    }

    public void CountUp()
    {
        ClickCount++;
    }
}
```

## 使い方（MonoBehaviour）

1. `SingletonMonoBehaviourBase<TSelf>` を継承し、コンポーネントをシーン内プレハブにアタッチします。
2. `Init()` を 1 度だけ呼び出します（例: セットアップスクリプトから）。基底クラスが `DontDestroyOnLoad` 設定と登録処理を担当します。

```csharp
public class SampleSingletonMono : SingletonMonoBehaviourBase<SampleSingletonMono>
{
    [SerializeField] private GameObject toastObject;

    protected override void OnInit()
    {
        toastObject.SetActive(false);
    }

    public void ToggleToast()
    {
        toastObject.SetActive(!toastObject.activeSelf);
    }
}
```

## サンプル解説

`Sample/` には最小構成のシーン（`SingletonSample.unity`）と補助スクリプトが入っています。

- `SingletonSetup`: シングルトンへの参照を保持し、`Init()` で MonoBehaviour シングルトンを初期化→C# シングルトンを生成します。
- `EntryPoint`: `Awake()` で `SingletonSetup.Init()` を呼んでから UI 初期化（`CallSingleton`）へ進みます。
- `CallSingleton`: UI ボタンのクリックを監視し、`SampleSingleton` のカウンタ更新と `SampleSingletonMono` のトースト表示切り替えを行います。両シングルトンの `Instance` アクセス例になっています。

サンプルシーンを読み込み、Play を押してボタンをクリックすると、共有状態が更新されトーストの表示も切り替わる様子が確認できます。

## Tips

- 各シングルトンは必ず 1 度だけ登録してください。同じ型を二重登録しようとするとエラーログが出て、余計なインスタンスは管理対象外になります。
- タイトルバックなどで一括リセットしたい場合は `SingletonManager.Instance.ResetInstance()`、終了処理では `SingletonManager.Instance.Release()` を呼び出します。
