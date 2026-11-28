#if IS_MIRRA
using MirraGames.SDK;
using UnityEngine;

public class MirraSaveData : SaveData
{
    private const string key = "playerData";
    private PrefsSaveData data;
    
    public override void Save()
    {
        if (!MirraSDK.IsInitialized)
            return;

        string saveData = JsonUtility.ToJson(data);
        MirraSDK.Data.SetString(key, saveData);
        MirraSDK.Data.Save();
    }

    private bool HasData()
    {
        return MirraSDK.Data.HasKey(key);
    }

    public override int Level
    {
        get => data.Level;
        set => data.Level = value;
    }
    public override int MaxLevel
    {
        get => data.MaxLevel;
        set => data.MaxLevel = value;
    }
    public override int Biom
    {
        get => data.Biom;
        set => data.Biom = value;
    }
    
    public override void ResetProgress()
    {
        Level = 0;
        Biom = 0;
        MaxLevel = 0;
        Save();
    }
    
    public override void FirstLoad()
    {
        if (HasData())
            data = JsonUtility.FromJson<PrefsSaveData>(MirraSDK.Data.GetString(key));
        else
            data = new();
    }
}
#endif