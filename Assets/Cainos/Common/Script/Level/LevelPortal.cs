using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPortal : MonoBehaviour
{
    [SerializeField] private LevelCoinProgress coinProgress;
    [SerializeField] private LevelMessageUI messageUI;
    [SerializeField] private SpriteRenderer portalSprite;
    [SerializeField] private Color lockedColor = new Color(1f, 1f, 1f, 0.35f);
    [SerializeField] private Color openColor = Color.white;
    [SerializeField] private bool logBlockedAttempts = true;

    private bool isOpen;
    private bool isChangingScene;

    private void Awake()
    {
        ResolveDependencies();
        UpdatePortalState();
    }

    private void OnEnable()
    {
        ResolveDependencies();

        if (coinProgress != null)
        {
            coinProgress.ProgressChanged += UpdatePortalState;
        }
    }

    private void OnDisable()
    {
        if (coinProgress != null)
        {
            coinProgress.ProgressChanged -= UpdatePortalState;
        }
    }

    private void Start()
    {
        ResolveDependencies();
        UpdatePortalState();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isChangingScene || !IsPlayer(other)) return;

        ResolveDependencies();
        UpdatePortalState();

        if (coinProgress == null)
        {
            const string message = "LevelPortal: LevelCoinProgress is missing.";
            Debug.LogWarning(message);
            messageUI?.Show(message);
            return;
        }

        if (!isOpen)
        {
            if (logBlockedAttempts)
            {
                string message = $"Portal locked. Coins: {coinProgress.CollectedCoins}/{coinProgress.MaxCoins}. Need: {coinProgress.RequiredCoins}.";
                Debug.Log(message);
                messageUI?.Show(message);
            }

            return;
        }

        CompleteLevel();
    }

    private void CompleteLevel()
    {
        const string message = "Level completed.";

        isChangingScene = true;
        Debug.Log(message);
        messageUI?.Show(message);

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("No next level in Build Settings.");
        }
    }

    private void UpdatePortalState()
    {
        isOpen = coinProgress != null && coinProgress.IsLevelComplete;

        if (portalSprite != null)
        {
            portalSprite.color = isOpen ? openColor : lockedColor;
        }
    }

    private void ResolveDependencies()
    {
        if (coinProgress == null)
        {
            coinProgress = LevelCoinProgress.Instance != null
                ? LevelCoinProgress.Instance
                : FindFirstObjectByType<LevelCoinProgress>();
        }

        if (messageUI == null)
        {
            messageUI = FindFirstObjectByType<LevelMessageUI>();
        }

        if (portalSprite == null)
        {
            portalSprite = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private bool IsPlayer(Collider2D other)
    {
        return other.GetComponent<PlayerCollector>() != null ||
               other.GetComponentInParent<PlayerCollector>() != null;
    }
}
