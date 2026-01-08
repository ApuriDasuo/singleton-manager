using UnityEngine;
using UnityEngine.UI;

public class CallSingleton : MonoBehaviour
{
    [SerializeField] private Button button;

    public void Init()
    {
        button.onClick.AddListener(OnClickButton);
    }

    private void OnClickButton()
    {
        SampleSingleton.Instance.OnClict();
        Debug.Log($"クリック回数：{SampleSingleton.Instance.ClickCount}");
        SampleSingletonMono.Instance.ChangeToastActive();
    }
}
