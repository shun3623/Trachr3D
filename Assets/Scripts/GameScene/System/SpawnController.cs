using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnController : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private GameObject storyPanel;
    [SerializeField] private GameObject gameUI;

    [Header("敵の参照")]
    [SerializeField] private GameObject enemyParent;
    [SerializeField] private Transform[] enemySpawnPoints;

    [Header("システム参照")]
    [SerializeField] private SanitySystem sanitySystem;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private CameraController cameraController;

    [Header("フラグ")]
    public bool canInteract = true;
    private bool isPanelShowing = false;

    private void Update()
    {
        // パネル表示中に Enter キーが押されたらゲームスタート
        if (isPanelShowing && Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            StartGame();
        }
    }

    public void Interact()
    {
        if (!canInteract) return;
        canInteract = false;

        // ストーリーパネルを表示
        if(storyPanel != null)
        {
            storyPanel.SetActive(true);
            isPanelShowing = true;
        }

        // パネル表示中はプレイヤーの移動とカメラの回転、正気度の減少を一時停止
        if (playerController != null) playerController.enabled = false;
        if(cameraController != null) cameraController.enabled = false;
        if (sanitySystem != null) sanitySystem.enabled = false;
        // ゲームUIも非表示
        if(gameUI != null) gameUI.SetActive(false);
    }

    // Enterキーを押したときに実行されるゲーム開始処理
    private void StartGame()
    {
        isPanelShowing = false;

        // パネルを非表示にする
        if(storyPanel != null)
        {
            storyPanel.SetActive(false);
        }

        // プレイヤーの操作を再開
        if (playerController != null) playerController.enabled = true;
        // カメラの回転を再開
        if (cameraController != null) cameraController.enabled = true;
        // 正気度の減少開始
        if (sanitySystem != null) sanitySystem.enabled = true;
        // ゲームUI表示
        if (gameUI != null) gameUI.SetActive(true);

        // 敵をランダムな位置に配置して出現させる
        SpawnEnemyAtRandomPoint();

        // 初期アイテムのColliderを消す
        GetComponent<Collider>().enabled = false;

        // UI指示表示
        GameManager.Instance.StartItemSearchTask();
    }

    private void SpawnEnemyAtRandomPoint()
    {
        if (enemyParent == null) return;

        // スポーン候補位置が設定されている場合、ランダムに選んで移動
        if(enemySpawnPoints != null && enemySpawnPoints.Length > 0)
        {
            int randomIndex = Random.Range(0, enemySpawnPoints.Length);
            enemyParent.transform.position = enemySpawnPoints[randomIndex].position;
            enemyParent.transform.rotation = enemySpawnPoints[randomIndex].rotation;
        }

        // 非表示/停止にしていた敵をアクティブ化して巡回開始
        enemyParent.SetActive(true);
    }
}
