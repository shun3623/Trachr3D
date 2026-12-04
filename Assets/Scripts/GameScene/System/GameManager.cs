using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // どこからでも GameManager.Instance で呼び出せるようにする
    public static GameManager Instance { get; private set; }

    [Header("参照設定")]
    [SerializeField] private ItemSpawner itemSpawner;
    [SerializeField] private PlayerInteraction playerInteraction;

    [Header("タスク設定")]
    [SerializeField] private int totalItem;             // 集めるアイテム
    private int currentItemCount = 0;

    [Header("UI設定")]
    [SerializeField] private TextMeshProUGUI taskText;  // 画面上のタスク表示

    [Header("シーン遷移設定")]
    [SerializeField] private string clearSceneName;      // クリア後のシーン名
    [SerializeField] private float transitionDelay;     // クリア後の演出待ち時間
    public string failedSceneName;    // ゲームオーバー後のシーン名

    private bool isCleared = false;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateTaskUI("周辺を調べる");
    }

    // タスク開始時に外から呼ぶ
    public void StartItemSearchTask()
    {
        UpdateTaskUI($"残りのパーツを回収する({currentItemCount}/{totalItem})");

        itemSpawner.SpawnItems();
    }

    // アイテムを拾ったときに外から呼ぶメソッド
    public void AddItem()
    {
        if (isCleared) return;

        currentItemCount++;
        UpdateTaskUI($"残りのパーツを回収する({currentItemCount}/{totalItem})");

        // クリア条件チェック
        if(currentItemCount >= totalItem)
        {
            isCleared = true;

            // クリアが決まった瞬間に操作をロック
            if(playerInteraction != null)
            {
                playerInteraction.LockInteraction();
            }

            Invoke(nameof(LoadClearScene), transitionDelay);
        }
    }

    // UIテキストの書き換え
    public void UpdateTaskUI(string message)
    {
        if(taskText != null)
        {
            taskText.text = message;
        }
    }

    // シーン遷移実行
    private void LoadClearScene()
    {
        Time.timeScale = 1f;    // 時間停止などを解除

        if(SceneFader.Instance != null)
        {
            // 2秒かけてフェードアウトしてクリアシーンへ
            SceneFader.Instance.FadeToScene(clearSceneName, Color.white, 2.0f);
        }
        else
        {
            SceneManager.LoadScene(clearSceneName);
        }
    }
}
