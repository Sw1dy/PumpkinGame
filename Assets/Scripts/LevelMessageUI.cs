using TMPro;
using UnityEngine;

public class LevelMessageUI : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private float visibleDuration = 3f;

    private float hideTimer;

    private void Awake()
    {
        if (messageText == null)
        {
            messageText = CreateMessageText();
        }

        Hide();
    }

    private void Update()
    {
        if (messageText == null || !messageText.gameObject.activeSelf)
        {
            return;
        }

        hideTimer -= Time.deltaTime;

        if (hideTimer <= 0f)
        {
            Hide();
        }
    }

    public void Show(string message)
    {
        if (messageText == null)
        {
            return;
        }

        messageText.text = message;
        messageText.gameObject.SetActive(true);
        hideTimer = visibleDuration;
    }

    private void Hide()
    {
        if (messageText != null)
        {
            messageText.gameObject.SetActive(false);
        }
    }

    private TMP_Text CreateMessageText()
    {
        GameObject messageObject = new GameObject("PortalMessageText", typeof(RectTransform), typeof(TextMeshProUGUI));
        messageObject.transform.SetParent(transform, false);

        RectTransform rectTransform = messageObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 1f);
        rectTransform.anchorMax = new Vector2(0.5f, 1f);
        rectTransform.anchoredPosition = new Vector2(0f, -110f);
        rectTransform.sizeDelta = new Vector2(900f, 80f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);

        TextMeshProUGUI text = messageObject.GetComponent<TextMeshProUGUI>();
        text.fontSize = 42f;
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = true;
        text.color = Color.white;

        return text;
    }
}
