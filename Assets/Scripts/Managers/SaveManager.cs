using UnityEngine;

/// <summary>저장/불러오기 (PlayerPrefs 기반). 키는 SaveKeys 에 모아둔다.</summary>
public class SaveManager : Singleton<SaveManager>
{
    protected override bool Persistent => true;

    // ---- Int ----
    public void SaveInt(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
        PlayerPrefs.Save();
    }

    public int LoadInt(string key, int defaultValue = 0) => PlayerPrefs.GetInt(key, defaultValue);

    // ---- Float ----
    public void SaveFloat(string key, float value)
    {
        PlayerPrefs.SetFloat(key, value);
        PlayerPrefs.Save();
    }

    public float LoadFloat(string key, float defaultValue = 0f) => PlayerPrefs.GetFloat(key, defaultValue);

    // ---- String ----
    public void SaveString(string key, string value)
    {
        PlayerPrefs.SetString(key, value);
        PlayerPrefs.Save();
    }

    public string LoadString(string key, string defaultValue = "") => PlayerPrefs.GetString(key, defaultValue);

    // ---- Bool (int 0/1 로 저장) ----
    public void SaveBool(string key, bool value) => SaveInt(key, value ? 1 : 0);

    public bool LoadBool(string key, bool defaultValue = false) => LoadInt(key, defaultValue ? 1 : 0) == 1;

    // ---- 관리 ----
    public bool HasKey(string key) => PlayerPrefs.HasKey(key);

    public void DeleteKey(string key)
    {
        PlayerPrefs.DeleteKey(key);
        PlayerPrefs.Save();
    }

    public void ClearAll()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}
