using System;
using System.Collections.Generic;
using UnityEngine;

public class LocalizationService : MonoBehaviour
{
    [System.Serializable]
    public class LanguageData
    {
        public SystemLanguage language;
        public List<LocalizationEntry> entries;
    }

    [System.Serializable]
    public class LocalizationEntry
    {
        public LocalizationKeys key;
        public string text;
    }

    [Header("Language Settings")]
    [SerializeField] private SystemLanguage defaultLanguage = SystemLanguage.English;
    [SerializeField] private List<LanguageData> languages = new List<LanguageData>();

    private Dictionary<LocalizationKeys, string> _currentLocalization = new Dictionary<LocalizationKeys, string>();
    private SystemLanguage _currentLanguage;

    public event Action OnLanguageChanged;

    private void Awake()
    {
        SetLanguage(defaultLanguage);
    }

    public void SetLanguage(SystemLanguage language)
    {
        _currentLanguage = language;
        LoadLanguage(language);
        OnLanguageChanged?.Invoke();
    }

    private void LoadLanguage(SystemLanguage language)
    {
        _currentLocalization.Clear();

        var languageData = languages.Find(l => l.language == language);

        if (languageData == null)
        {
            Debug.LogWarning($"Language {language} not found, using default");
            languageData = languages.Find(l => l.language == defaultLanguage);
        }

        if (languageData != null)
        {
            foreach (var entry in languageData.entries)
            {
                _currentLocalization[entry.key] = entry.text;
            }
        }
        else
        {
            Debug.LogError("No localization data found!");
        }
    }

    public string Get(LocalizationKeys key)
    {
        if (_currentLocalization.TryGetValue(key, out string text))
        {
            return text;
        }

        Debug.LogWarning($"Localization key {key} not found for language {_currentLanguage}");
        return key.ToString();
    }

    public List<SystemLanguage> GetAvailableLanguages()
    {
        var availableLanguages = new List<SystemLanguage>();
        foreach (var langData in languages)
        {
            availableLanguages.Add(langData.language);
        }
        return availableLanguages;
    }

    public SystemLanguage GetCurrentLanguage() => _currentLanguage;
}