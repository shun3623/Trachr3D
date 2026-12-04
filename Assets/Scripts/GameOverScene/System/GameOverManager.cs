using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.IMGUI.Controls;

public class GameOverManager : MonoBehaviour
{
    [Header("テキスト参照")]
    [SerializeField] private TextMeshProUGUI retryText;
    [SerializeField] private TextMeshProUGUI titleText;

    [Header("シーン設定")]
    [SerializeField] private string gameSceneName;
    [SerializeField] private string titleSceneName;

    [Header("文字色設定")]
    [SerializeField] private Color selectedColor = Color.red;
    [SerializeField] private Color unselectedColor = Color.white;

    private int selectedIndex = 0;  // 0: リトライ, 1: タイトル
    private bool isTransitioning = false;

    void Start()
    {
        UpdateTextColors();
    }

    void Update()
    {
        if (isTransitioning) return;

        if(Keyboard.current != null)
        {
            // 左右矢印キーで選択項目を切り替え
            if(Keyboard.current.leftArrowKey.wasPressedThisFrame)
            {
                selectedIndex = 0;
                UpdateTextColors();
            }
            else if(Keyboard.current.rightArrowKey.wasPressedThisFrame)
            {
                selectedIndex = 1;
                UpdateTextColors();
            }

            // Enterキーで決定
            if(Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame)
            {
                SelectOption();
            }
        }
    }

    // 文字色の更新処理
    private void UpdateTextColors()
    {
        if(retryText != null)
        {
            retryText.color = (selectedIndex == 0) ? selectedColor : unselectedColor;
        }

        if(titleText != null)
        {
            titleText.color = (selectedIndex == 1) ? selectedColor : unselectedColor;
        }
    }

    // 決定時のシーン遷移
    private void SelectOption()
    {
        isTransitioning = true;
        string nextScene = (selectedIndex == 0) ? gameSceneName : titleSceneName;

        UnityEngine.SceneManagement.SceneManager.LoadScene(nextScene);
    }
}
