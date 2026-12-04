using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("参照")]
    public NavMeshAgent agent;
    public Transform player;

    [Header("パトロール設定")]
    public Transform[] waypoints;           // 循環するポイントのリスト
    private int currentWaypointIndex = -1;   // 現在目指しているポイントの番号

    [Header("検知認定")]
    public float detectionRange;      // プレイヤーを察知する距離(メートル)
    private bool isChasing = false;         // 現在追跡中かどうか

    // --- スタック対策用変数 ---
    private float stuckTimer = 0f;
    private const float STUCK_THRESHOLD_TIME = 2.0f;    // 2秒間ハマったらスタックと判定

    void Start()
    {
        // NavMeshAgentがインスペクターで未設定なら自動取得
        if(agent == null)
        {
            agent = GetComponent<NavMeshAgent>();
        }

        // 最初の巡回ポイントへ移動開始
        MoveToNextWaypoint();
    }

    void Update()
    {
        if (player == null) return;

        // 敵とプレイヤーの間の距離を計算する
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // --- プレイヤーを捕まえたときの処理 ---
        if(distanceToPlayer <= 1f)
        {
            CatchPlayer();
            return;
        }

        // --- 状態切り替え ---
        if (distanceToPlayer <= detectionRange)
        {
            // プレイヤーが検知範囲内に入ったら追跡開始
            isChasing = true;
        }
        else if(isChasing && distanceToPlayer > detectionRange * 1.5f)
        {
            // プレイヤーが遠くに逃げたら巡回に戻る
            isChasing = false;
            MoveToNextWaypoint();
        }

        // --- 行動処理 ---
        if(isChasing)
        {
            // プレイヤーを追跡
            agent.SetDestination(player.position);

            // 常にプレイヤーを直視させる(傾き防止でY軸のみ固定)
            Vector3 targetPos = new Vector3(player.position.x, transform.position.y, player.position.z);
            transform.LookAt(targetPos);
        }
        else
        {
            // 巡回中 : 目的地に到着したかチェック
            // PathPendingがfalse(経路計算完了)かつ、残り距離が0.5メートル以下
            if(!agent.pathPending && agent.remainingDistance <= 0.5f)
            {
                // 次のポイントへ向かう
                MoveToNextWaypoint();
            }
        }

        // 毎フレームスタックしていないか監視
        CheckStuck();
    }

    // プレイヤーを捕まえたときの処理
    private void CatchPlayer()
    {
        // Enemy自身の移動とAI(ナビメッシュ)思考を停止
        if(agent != null)
        {
            agent.isStopped = true;     // ナビメッシュの移動を停止
        }
        this.enabled = false;           // EnemyController の Update 実行をストップ

        // プレイヤーの移動を止める
        if(player != null && player.TryGetComponent(out PlayerController playerCtrl))
        {
            playerCtrl.enabled = false;
        }

        // カメラのジャンプスケア演出を呼ぶ
        if(player != null && player.TryGetComponent(out CameraController camCtrl))
        {
            camCtrl.PlayCaughtSequence(transform);
        }
    }

    // ランダムに次のパトロールポイントをセットする処理
    void MoveToNextWaypoint()
    {
        if (waypoints.Length == 0) return;      // ポイントが一つもない場合は何もしない

        // ポイントが2つ以上ある場合、前回と同じポイントが連続で選ばれないようにする
        int nextIndex = currentWaypointIndex;
        if(waypoints.Length > 1)
        {
            while(nextIndex == currentWaypointIndex)
            {
                // Ramdom.Rangeで次のポイントをランダムに決める
                nextIndex = Random.Range(0, waypoints.Length);
            }
        }
        else
        {
            nextIndex = 0;
        }

        // 次のポイントの番号を代入
        currentWaypointIndex = nextIndex;

        // 現在のポイントを目的地に設定
        agent.SetDestination(waypoints[currentWaypointIndex].position);
    }

    // スタック検知と自動復帰
    void CheckStuck()
    {
        // 目的地があり、かつ速度が0.5 m/s 以下なら引っかかっているとみなす
        // 目的地に1.5m以内に接近しているときはスタック判定しない
        if(agent.hasPath && agent.remainingDistance > 1.5f && agent.hasPath && agent.velocity.sqrMagnitude < 0.25f)
        {
            stuckTimer += Time.deltaTime;

            // 指定時間以上引っかかり続けたら強制解除
            if(stuckTimer >= STUCK_THRESHOLD_TIME)
            {
                stuckTimer = 0f;

                if(isChasing)
                {
                    // 追跡中にスタックしたら、一時的に追跡をあきらめて別のパトロール地点へ向かわせる
                    isChasing = false;
                    MoveToNextWaypoint();
                }
                else
                {
                    // 巡回中ならあきらめて別のランダムポイントへ向かわせる
                    MoveToNextWaypoint();
                }
            }
        }
        else
        {
            stuckTimer = 0f;    // スムーズに動いているときはタイマーリセット
        }
    }

    // エディタ上で検知範囲を赤い円で視覚表示する(確認用)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
