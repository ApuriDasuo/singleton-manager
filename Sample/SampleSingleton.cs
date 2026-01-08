public class SampleSingleton : SingletonClassBase<SampleSingleton>
{
    public int ClickCount { get; private set; }

    protected override void OnInit()
    {
        ClickCount = 0;
    }

    public void OnClict()
    {
        ClickCount++;
    }
}
