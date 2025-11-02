using System;
using System.Collections.Generic;
using UnityEngine;

public interface ISaveManager { void Save(string key, string json); string Load(string key); }

public class SaveManager : ISaveManager
{
    private const string PREFIX = "stackndrop_v1_";

    public void Save(string key, string json)
    {
        PlayerPrefs.SetString(PREFIX + key, json);
        PlayerPrefs.Save();
    }

    public string Load(string key)
    {
        return PlayerPrefs.GetString(PREFIX + key, null);
    }
}
