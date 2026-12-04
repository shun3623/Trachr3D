using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance { get; private set; }

    [Header("UI参照")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private Image fadeImage;

    private Coroutine currentFadeCoroutine;     // 実行中のコルーチン保持用
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // シーンが始まった瞬間に画面の暗転を解除
        if(fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
        }
    }

    // 指定した色にフェードしながらシーン遷移する汎用メソッド
    public void FadeToScene(string sceneName, Color fadeColor, float duration)
    {
        if(fadeImage == null || fadeCanvasGroup == null)
        {
            if (!string.IsNullOrEmpty(sceneName))
            {
                SceneManager.LoadScene(sceneName);
            }
            return;
        }

        // 既にフェード処理が実行中なら前の処理を停止する
        if(currentFadeCoroutine != null)
        {
            StopCoroutine(currentFadeCoroutine);
        }
        currentFadeCoroutine = StartCoroutine(FadeOutRoutine(sceneName, fadeColor, duration));
    }

    private IEnumerator FadeOutRoutine(string sceneName, Color fadeColor, float duration)
    {
        if(fadeImage != null)fadeImage.color = fadeColor;
        float timer = 0f;

        while(timer < duration)
        {
            // fadeImage または fadeCanvasGroup が破棄されていたら安全に中断する
            if (fadeImage == null || fadeCanvasGroup == null)
            {
                if (!string.IsNullOrEmpty(sceneName)) SceneManager.LoadScene(sceneName);
                yield break;
            }
            timer += Time.unscaledDeltaTime;        // スロー演出が入っても止まらないようにunscaledを使用
            fadeCanvasGroup.alpha = Mathf.Clamp01(timer / duration);
            yield return null;
        }

        if(fadeCanvasGroup != null)fadeCanvasGroup.alpha = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
