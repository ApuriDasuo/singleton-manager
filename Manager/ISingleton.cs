public interface ISingleton
{
    /// <summary> 初期化時 </summary>
    public void Init();

    /// <summary> タイトルバックなどの、解放されない初期化 </summary>
    public void ResetInstance();

    /// <summary> 解放時 </summary>
    public void Release();
}
