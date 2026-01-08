using UnityEngine;

public class SampleSingletonMono : SingletonMonoBehaviourBase<SampleSingletonMono>
{
    [SerializeField] private GameObject toastObject;

    protected override void OnInit()
    {
        toastObject.SetActive(false);
    }

    public void ChangeToastActive()
    {
        toastObject.SetActive(!toastObject.activeSelf);
    }
}
