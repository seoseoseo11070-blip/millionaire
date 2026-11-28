using UnityEngine;
using UnityEngine.UI;

public class TitleRulesOverlay : MonoBehaviour
{
    public const string PrefsSeenKey = "TitleRulesSeen";

    public static bool IsRulesVisible { get; private set; }

    [Header("スタートボタン")]
    [SerializeField] private Button startButton;

    [Header("初回だけ")]
    [SerializeField] private bool onlyFirstTime = true;

    private Image rulesImage;

    void Awake()
    {
        rulesImage = GetComponent<Image>();
    }

    void Start()
    {
        bool shouldShow = true;
        if (onlyFirstTime && PlayerPrefs.GetInt(PrefsSeenKey, 0) == 1)
            shouldShow = false;

        if (shouldShow)
            ShowRules();
        else
            HideRules(saveSeen: false);
    }

    void Update()
    {
        if (!IsRulesVisible) return;

        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb != null &&
            (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame))
        {
            HideRules(saveSeen: true);
        }
    }

    void ShowRules()
    {
        IsRulesVisible = true;

        if (rulesImage != null)
        {
            rulesImage.enabled = true;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
        }

        if (startButton != null)
            startButton.interactable = false;
    }

    void HideRules(bool saveSeen)
    {
        IsRulesVisible = false;

        if (rulesImage != null)
            rulesImage.enabled = false;

        gameObject.SetActive(false);

        if (startButton != null)
            startButton.interactable = true;

        if (saveSeen && onlyFirstTime)
        {
            PlayerPrefs.SetInt(PrefsSeenKey, 1);
            PlayerPrefs.Save();
        }
    }

    // デバッグ用
    public static void ResetSeenFlag()
    {
        PlayerPrefs.DeleteKey(PrefsSeenKey);
        PlayerPrefs.Save();
    }
}