using UnityEngine;
using UnityEngine.InputSystem;

public class TitleManager : MonoBehaviour
{
    [Header("シーン遷移設定")]
    [SerializeField] private string nextSceneName;
    [SerializeField] private float fadeDuration;

    private bool isTransitioing = false;    // 連打防止フラグ

    void Update()
    {
        if (isTransitioing) return;

        if(Keyboard.current != null)
        {
            // メインのEnterキーまたはテンキーのEnterが押されたかチェック
            if(Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame)
            {
                StartGame();
            }
        }
    }

    private void StartGame()
    {
        isTransitioing = true;  // 二重処理を防止

        if(SceneFader.Instance != null)
        {
            // フェードしながらゲームシーンへ遷移
            SceneFader.Instance.FadeToScene(nextSceneName, Color.black, fadeDuration);
        }
    }
}
