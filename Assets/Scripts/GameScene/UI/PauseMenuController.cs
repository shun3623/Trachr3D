using UnityEngine;
using UnityEngine.InputSystem;


public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private GameObject itemMenuCanvas;

    [Header("UI切り替え参照")]
    [SerializeField] private GameObject gameUI;

    [Header("参照")]
    [SerializeField] private CameraController CameraCtr;

    private bool isOpen = false;

    public void OnPause(InputValue value)
    {
        // キーが押された瞬間だけ実行
        if (value.isPressed)
        {
            if (isOpen)
                CloseMenu();
            else
                OpenMenu();
        }
    }

    void OpenMenu()
    {
        isOpen = true;
        itemMenuCanvas.SetActive(true);

        // プレイ中のUIを一括非表示
        if (gameUI != null) gameUI.SetActive(false);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;     // マウスカーソルを解放
        Cursor.visible = true;

        // カメラ視点操作ロック
        CameraCtr.enabled = false;
    }

    void CloseMenu()
    {
        isOpen = false;
        itemMenuCanvas.SetActive(false);

        // プレイ中のUIを一括再表示
        if (gameUI != null) gameUI.SetActive(true);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;   // マウスカーソルを固定
        Cursor.visible = false;

        CameraCtr.enabled = true;
    }
}
