using UnityEngine;

public class EntryPoint : MonoBehaviour
{
    [SerializeField] private SingletonSetup singletonSetup;
    [SerializeField] private CallSingleton callSingleton;

    private void Awake()
    {
        // 起動時に一度だけSingletonの初期化を行う
        singletonSetup.Init();

        callSingleton.Init();
    }
}
