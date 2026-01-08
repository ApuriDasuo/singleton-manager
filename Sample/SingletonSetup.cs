using UnityEngine;

public class SingletonSetup : MonoBehaviour
{
    [SerializeField] private SampleSingletonMono sampleSingletonMono;

    public void Init()
    {
        // SingletonMonoBehaviour初期化
        sampleSingletonMono.Init();

        // Singletonクラス初期化
        new SampleSingleton();
    }
}
