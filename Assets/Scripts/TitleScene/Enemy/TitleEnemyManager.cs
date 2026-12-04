using System.Collections;
using UnityEngine;

public class TitleEnemyManager : MonoBehaviour
{
    [Header("敵のオブジェクト")]
    [SerializeField] private GameObject enemyObject;

    [Header("消える / 現れる間隔")]
    [SerializeField] private float minHideTime;     // 消えている最小時間
    [SerializeField] private float maxHideTime;     // 消えている最大時間
    [SerializeField] private float minShowTime;     // 出現している最小時間
    [SerializeField] private float maxShowTime;     // 出現している最大時間

    [Header("出現ポイント")]
    [SerializeField] private Transform[] spawnPoints;

    void Start()
    {
        if(enemyObject != null)
        {
            StartCoroutine(ToggleEnemyRoutine());
        }
    }

    private IEnumerator ToggleEnemyRoutine()
    {
        while(true)
        {
            // --- 敵を非表示にする ---
            enemyObject.SetActive(false);

            // ランダムな時間待つ
            float hideDuration = Random.Range(minHideTime, maxHideTime);
            yield return new WaitForSeconds(hideDuration);

            // --- 出現場所を変更 ---
            if(spawnPoints.Length > 0)
            {
                int randomIndex = Random.Range(0, spawnPoints.Length);
                enemyObject.transform.position = spawnPoints[randomIndex].position;
                enemyObject.transform.rotation = spawnPoints[randomIndex].rotation;
            }

            // --- 敵を表示する ---
            enemyObject.SetActive(true);

            // ランダムな時間待つ
            float showDuration = Random.Range(minShowTime, maxShowTime);
            yield return new WaitForSeconds(showDuration);
        }
    }
}
