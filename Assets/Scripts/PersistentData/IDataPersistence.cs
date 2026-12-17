
public interface IDataPersistence
{
    void LoadData(GameData data);

    void SaveData(ref GameData data);

    public bool IsDataLoaded { get; }
}
