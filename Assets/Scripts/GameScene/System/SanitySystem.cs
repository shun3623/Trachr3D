using UnityEngine;
using UnityEngine.UI;

public class SanitySystem : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private PlayerInteraction playerInteraction;
    [Header("正気度設定")]
    [SerializeField] private float maxSanity = 60f;
    [SerializeField] private Slider sanitySlider;

    [Header("画面変化演出")]
    [SerializeField] private Image SanityOverlayImage;
    [SerializeField] private Color warningColor = new Color(0f, 0.1f, 0.3f, 1f);     // 正気度50%以下で帯びる色

    [Header("ゲームオーバー設定")]
    [SerializeField] private string gameOverSceneName;
    [SerializeField] private float fadeDuration;

    [Header("正気度0 SE設定")]
    [SerializeField] private AudioSource seAudioSource;
    [SerializeField] private AudioClip noiseSE;
    private bool hasPlayedNoiseSE = false;

    private float currentSanity;
    private bool isGameOver = false;

    void Start()
    {
        currentSanity = maxSanity;

        if(sanitySlider != null)
        {
            sanitySlider.maxValue = maxSanity;
            sanitySlider.value = currentSanity;
        }

        // 演出用パネルの初期状態
        if(SanityOverlayImage != null)
        {
            Color c = warningColor;
            c.a = 0f;
            SanityOverlayImage.color = c;
        }
    }

    void Update()
    {
        if (isGameOver) return;

        // 画像が破棄されていたら処理しない
        if (SanityOverlayImage == null) return;

        // 時間経過で正気度を減らす
        currentSanity -= Time.deltaTime;
        currentSanity = Mathf.Max(currentSanity, 0f);

        if(sanitySlider != null)
        {
            sanitySlider.value = currentSanity;
        }

        // 正気度の割合(1.0 ～ 0.0)を計算
        float sanityRatio = currentSanity / maxSanity;

        // 50％以下になったら、0に近づくにつれて画面を徐々に暗くする
        if(SanityOverlayImage != null)
        {
            if(sanityRatio <= 0.5f)
            {
                // 50%のときalpha=0、0%のときalpha=0.85
                float targetAlpha = Mathf.InverseLerp(0.5f, 0f, sanityRatio) * 0.85f;

                Color c = warningColor;
                c.a = targetAlpha;
                SanityOverlayImage.color = c;
            }
            else
            {
                Color c = warningColor;
                c.a = 0f;
                SanityOverlayImage.color = c;
            }
        }

        // 正気度が0になったらゲームオーバー
        if(currentSanity <= 0f)
        {
            if(currentSanity <= 0 && !hasPlayedNoiseSE)
            {
                hasPlayedNoiseSE = true;

                if(seAudioSource != null && noiseSE != null)
                {
                    seAudioSource.PlayOneShot(noiseSE);
                }
            }

            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        isGameOver = true;

        if(playerInteraction != null)
        {
            playerInteraction.LockInteraction();
        }

        // ゲーム画面用の SceneFader を呼び出してフェードアウト
        if(SceneFader.Instance != null)
        {
            SceneFader.Instance.FadeToScene(gameOverSceneName, Color.black, fadeDuration);
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(gameOverSceneName);
        }

        // ゲームオーバーが確定したら自身のUpdateも止める
        this.enabled = false;
    }
}
