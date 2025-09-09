using UnityEngine;

public class MainGame : MonoBehaviour
{
    /// <summary>
    /// Singleton
    /// </summary>
    public static MainGame Instance { get; private set; }
    /// <summary>
    /// SerializeField
    /// </summary>
    [SerializeField] GameObject loadingPrefab;
    [SerializeField] GameObject UiCanvas;
    ////private LoadingSceneControl loadingUI;
    /////// <summary>
    /////// Define
    /////// </summary>
    ////private int TotalLoadingStep = 4;
    ////private int CurrentLoadingStep = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }
}
