using UnityEngine;
using UnityEngine.InputSystem;

public class ClearManager : MonoBehaviour
{
    [Header("シーン遷移設定")]
    [SerializeField] private string nextSceneName;
    [SerializeField] private float fadeDuration;

    private bool isTransitioing = false;

    void Update()
    {
        if (isTransitioing) return;

        if (Keyboard.current != null)
        {
            // メインのEnterキーまたはテンキーのEnterが押されたかチェック
            if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame)
            {
                ReturnTitle();
            }
        }
    }

    private void ReturnTitle()
    {
        isTransitioing = true;  // 二重処理を防止

        if (SceneFader.Instance != null)
        {
            // フェードしながらゲームシーンへ遷移
            SceneFader.Instance.FadeToScene(nextSceneName, Color.white, fadeDuration);
        }
    }
}
