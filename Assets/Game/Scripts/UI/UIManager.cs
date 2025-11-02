using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using R3;
using System;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private RectTransform messagePanel;
    [SerializeField] private float showDuration = 2f;

    private CompositeDisposable _disposables = new CompositeDisposable();
    private LocalizationService _localization;

    [Inject]
    private void Construct(LocalizationService localization)
    {
        _localization = localization;
    }

    private void OnDestroy()
    {
        _disposables.Dispose();
    }

    public void ShowMessage(LocalizationKeys key)
    {
        string text = _localization?.Get(key) ?? key.ToString();
        ShowMessageInternal(text);
    }

    public void ShowMessage(LocalizationKeys key, params object[] args)
    {
        string text = _localization?.Get(key) ?? key.ToString();
        string formattedText = string.Format(text, args);
        ShowMessageInternal(formattedText);
    }

    public void ShowMessage(string text)
    {
        ShowMessageInternal(text);
    }

    private void ShowMessageInternal(string text)
    {
        _disposables.Clear();

        if (messageText != null)
            messageText.text = text;

        if (messagePanel != null)
        {
            messagePanel.gameObject.SetActive(true);
        }

        Observable.Timer(TimeSpan.FromSeconds(showDuration))
            .Subscribe(_ =>
            {
                if (messagePanel != null)
                    messagePanel.gameObject.SetActive(false);
            })
            .AddTo(_disposables);
    }
}